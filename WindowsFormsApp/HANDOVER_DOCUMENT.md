# 시스템 모니터 프로젝트 인수인계 문서

## 1. 프로젝트 개요

### 1.1 프로젝트 목적
로컬 PC의 시스템 리소스(디스크, CPU, 메모리, 네트워크)를 실시간으로 모니터링하고 시각화하는 Windows Forms 애플리케이션입니다.

### 1.2 기술 스택
| 항목 | 내용 |
|------|------|
| 프레임워크 | .NET Framework 4.7.2 |
| UI | Windows Forms |
| 차트 라이브러리 | LiveCharts (무료, MIT 라이선스) |
| 언어 | C# |
| IDE | Visual Studio |

### 1.3 주요 기능
- 디스크 사용량 표시 (%)
- CPU 사용량 실시간 그래프 (%)
- 메모리 사용량 실시간 그래프 (%)
- 네트워크 다운로드/업로드 속도 실시간 그래프 (Mbps)

---

## 2. 프로젝트 구조

```
WindowsFormsApp/
├── Form1.cs                 # 메인 폼 로직 (이벤트 처리, 차트 초기화)
├── Form1.Designer.cs        # 폼 UI 디자인 (컨트롤 배치, 속성 설정)
├── Form1.resx              # 폼 리소스 파일
├── SystemMonitor.cs        # 시스템 정보 수집 클래스
├── Program.cs              # 애플리케이션 진입점
├── packages.config         # NuGet 패키지 설정
└── WindowsFormsApp.csproj  # 프로젝트 설정 파일
```

---

## 3. 아키텍처 다이어그램

### 3.1 전체 시스템 구조

```mermaid
graph TB
    subgraph "Windows Forms Application"
        A[Program.cs<br/>애플리케이션 시작] --> B[Form1.cs<br/>메인 폼]
        B --> C[Form1.Designer.cs<br/>UI 컴포넌트]
        B --> D[SystemMonitor.cs<br/>시스템 정보 수집]
    end

    subgraph "외부 라이브러리"
        E[LiveCharts<br/>차트 시각화]
    end

    subgraph "Windows API"
        F[PerformanceCounter<br/>성능 카운터]
        G[DriveInfo<br/>디스크 정보]
        H[WMI<br/>시스템 정보]
    end

    B --> E
    D --> F
    D --> G
    D --> H
```

### 3.2 클래스 다이어그램

```mermaid
classDiagram
    class Form1 {
        -SystemMonitor systemMonitor
        -ChartValues~ObservableValue~ cpuValues
        -ChartValues~ObservableValue~ memoryValues
        -ChartValues~ObservableValue~ uploadValues
        -ChartValues~ObservableValue~ downloadValues
        -int maxDataPoints
        +Form1()
        -InitializeCharts()
        -Form1_Load()
        -UpdateTimer_Tick()
        #OnFormClosing()
    }

    class SystemMonitor {
        -PerformanceCounter cpuCounter
        -PerformanceCounter ramCounter
        -PerformanceCounter networkSentCounter
        -PerformanceCounter networkReceivedCounter
        -long? cachedTotalMemoryMB
        +SystemMonitor()
        -InitializeCounters()
        +GetCpuUsage() float
        +GetMemoryUsage() float
        +GetUsedMemoryMB() long
        +GetTotalMemoryMB() long
        +GetDiskUsage() float
        +GetNetworkSpeed() tuple
        +Dispose()
    }

    Form1 --> SystemMonitor : uses
```

---

## 4. 데이터 흐름

### 4.1 애플리케이션 시작 흐름

```mermaid
sequenceDiagram
    participant P as Program.cs
    participant F as Form1
    participant SM as SystemMonitor
    participant PC as PerformanceCounter

    P->>F: new Form1()
    F->>F: InitializeComponent()
    F->>SM: new SystemMonitor()
    SM->>PC: CPU 카운터 초기화
    SM->>PC: 메모리 카운터 초기화
    SM->>PC: 네트워크 카운터 초기화
    F->>F: InitializeCharts()
    F->>F: Form1_Load()
    Note over F: 타이머 시작 (1초 간격)
```

### 4.2 실시간 업데이트 흐름

```mermaid
sequenceDiagram
    participant T as Timer (1초)
    participant F as Form1
    participant SM as SystemMonitor
    participant C as Charts
    participant L as Labels

    loop 매 1초마다
        T->>F: UpdateTimer_Tick()
        F->>SM: GetCpuUsage()
        SM-->>F: CPU 사용률 (%)
        F->>C: cpuValues 업데이트
        F->>L: lblCpuValue 업데이트

        F->>SM: GetMemoryUsage()
        SM-->>F: 메모리 사용률 (%)
        F->>C: memoryValues 업데이트
        F->>L: lblMemoryValue 업데이트

        F->>SM: GetDiskUsage()
        SM-->>F: 디스크 사용률 (%)
        F->>L: lblDiskValue 업데이트

        F->>SM: GetNetworkSpeed()
        SM-->>F: (upload, download) Mbps
        F->>C: uploadValues, downloadValues 업데이트
        F->>L: lblUploadValue, lblDownloadValue 업데이트
    end
```

---

## 5. 상세 코드 설명

### 5.1 SystemMonitor.cs - 시스템 정보 수집 클래스

#### 클래스 역할
Windows Performance Counter API를 사용하여 시스템 리소스 정보를 수집합니다.

#### 주요 필드

```csharp
private PerformanceCounter cpuCounter;           // CPU 사용률 측정
private PerformanceCounter ramCounter;           // 사용 가능한 메모리 측정
private PerformanceCounter networkSentCounter;   // 네트워크 송신 속도
private PerformanceCounter networkReceivedCounter; // 네트워크 수신 속도
private long? cachedTotalMemoryMB;               // 총 메모리 캐시 (성능 최적화)
```

#### 메서드 상세 설명

| 메서드 | 반환 타입 | 설명 |
|--------|----------|------|
| `InitializeCounters()` | void | 성능 카운터 초기화. 네트워크 어댑터 자동 감지 |
| `GetCpuUsage()` | float | 현재 CPU 사용률 (0~100%) |
| `GetMemoryUsage()` | float | 현재 메모리 사용률 (0~100%) |
| `GetUsedMemoryMB()` | long | 사용 중인 메모리 (MB 단위) |
| `GetTotalMemoryMB()` | long | 총 메모리 용량 (MB 단위, 캐시됨) |
| `GetDiskUsage()` | float | C 드라이브 사용률 (0~100%) |
| `GetNetworkSpeed()` | (float, float) | (업로드, 다운로드) 속도 (Mbps) |
| `Dispose()` | void | 리소스 해제 |

#### 핵심 코드 분석

**1. 성능 카운터 초기화**
```csharp
private void InitializeCounters()
{
    // CPU 사용률: "Processor" 카테고리의 "% Processor Time" 카운터
    // "_Total"은 모든 CPU 코어의 평균값
    cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");

    // 사용 가능한 메모리(MB): "Memory" 카테고리의 "Available MBytes"
    ramCounter = new PerformanceCounter("Memory", "Available MBytes");

    // 네트워크: 첫 번째 활성 네트워크 어댑터 자동 선택
    var category = new PerformanceCounterCategory("Network Interface");
    var instanceNames = category.GetInstanceNames();
    if (instanceNames.Length > 0)
    {
        string networkInstance = instanceNames[0];
        networkSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", networkInstance);
        networkReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", networkInstance);
    }
}
```

**2. 메모리 사용률 계산**
```csharp
public float GetMemoryUsage()
{
    var availableMB = ramCounter?.NextValue() ?? 0;  // 사용 가능한 메모리
    var totalMemory = GetTotalMemoryMB();            // 총 메모리
    var usedMemory = totalMemory - availableMB;      // 사용 중인 메모리
    return totalMemory > 0 ? (usedMemory / totalMemory) * 100 : 0;
}
```

**3. 네트워크 속도 변환**
```csharp
public (float upload, float download) GetNetworkSpeed()
{
    float sent = networkSentCounter?.NextValue() ?? 0;      // Bytes/sec
    float received = networkReceivedCounter?.NextValue() ?? 0;

    // Bytes/sec → Mbps 변환 공식: (bytes * 8) / (1024 * 1024)
    float uploadMbps = (sent * 8) / (1024 * 1024);
    float downloadMbps = (received * 8) / (1024 * 1024);

    return (uploadMbps, downloadMbps);
}
```

---

### 5.2 Form1.cs - 메인 폼 로직

#### 클래스 역할
UI 초기화, 차트 설정, 타이머 기반 실시간 업데이트를 담당합니다.

#### 주요 필드

```csharp
private SystemMonitor systemMonitor;                    // 시스템 정보 수집기
private ChartValues<ObservableValue> cpuValues;         // CPU 차트 데이터
private ChartValues<ObservableValue> memoryValues;      // 메모리 차트 데이터
private ChartValues<ObservableValue> uploadValues;      // 업로드 차트 데이터
private ChartValues<ObservableValue> downloadValues;    // 다운로드 차트 데이터
private const int maxDataPoints = 60;                   // 차트에 표시할 최대 데이터 포인트 (60초)
```

#### 생명주기 흐름

```mermaid
stateDiagram-v2
    [*] --> 생성자호출: new Form1()
    생성자호출 --> UI초기화: InitializeComponent()
    UI초기화 --> 모니터생성: new SystemMonitor()
    모니터생성 --> 차트초기화: InitializeCharts()
    차트초기화 --> 폼로드대기
    폼로드대기 --> Form1_Load: 폼 표시됨
    Form1_Load --> 타이머시작: updateTimer.Start()
    타이머시작 --> 실행중

    실행중 --> UpdateTimer_Tick: 매 1초
    UpdateTimer_Tick --> 실행중

    실행중 --> 종료처리: 폼 닫기
    종료처리 --> 타이머정지: updateTimer.Stop()
    타이머정지 --> 리소스해제: systemMonitor.Dispose()
    리소스해제 --> [*]
```

#### 핵심 코드 분석

**1. 차트 초기화 (CPU 예시)**
```csharp
private void InitializeCharts()
{
    // 60개의 초기 데이터 포인트 생성 (모두 0)
    cpuValues = new ChartValues<ObservableValue>();
    for (int i = 0; i < maxDataPoints; i++)
    {
        cpuValues.Add(new ObservableValue(0));
    }

    // 차트 시리즈 설정
    cpuChart.Series = new SeriesCollection
    {
        new LineSeries
        {
            Values = cpuValues,
            Fill = System.Windows.Media.Brushes.Transparent,  // 채우기 없음
            Stroke = new SolidColorBrush(Color.FromRgb(255, 180, 100)),  // 주황색 선
            StrokeThickness = 2,
            PointGeometry = null  // 데이터 포인트 마커 없음
        }
    };

    // 축 설정
    cpuChart.AxisX.Add(new Axis { ShowLabels = false });  // X축 라벨 숨김
    cpuChart.AxisY.Add(new Axis { MinValue = 0, MaxValue = 100, ShowLabels = false });
    cpuChart.LegendLocation = LegendLocation.None;  // 범례 숨김
}
```

**2. 실시간 업데이트**
```csharp
private void UpdateTimer_Tick(object sender, EventArgs e)
{
    try
    {
        // CPU 업데이트: FIFO 방식 (가장 오래된 데이터 제거, 새 데이터 추가)
        float cpuUsage = systemMonitor.GetCpuUsage();
        cpuValues.RemoveAt(0);                              // 첫 번째 데이터 제거
        cpuValues.Add(new ObservableValue(cpuUsage));       // 새 데이터 추가
        lblCpuValue.Text = $"{cpuUsage:F0}%";               // 라벨 업데이트

        // ... (메모리, 디스크, 네트워크도 동일한 패턴)

        // Y축 동적 조정 (네트워크 차트)
        double maxDownload = downloadValues.Max(v => v.Value);
        if (downloadChart.AxisY.Count > 0)
        {
            // 최대값을 10의 배수로 올림하여 Y축 최대값 설정
            downloadChart.AxisY[0].MaxValue = Math.Max(10, Math.Ceiling(maxDownload / 10) * 10);
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Update error: {ex.Message}");
    }
}
```

---

### 5.3 Form1.Designer.cs - UI 디자인

#### UI 레이아웃

```mermaid
graph LR
    subgraph "Form1 (1400 x 300)"
        subgraph "mainPanel"
            A[lblTitle<br/>사용량 및 서버 상태]
            B[diskPanel<br/>150x200]
            C[cpuPanel<br/>320x200]
            D[memoryPanel<br/>320x200]
            E[downloadPanel<br/>240x200]
            F[uploadPanel<br/>240x200]
        end
    end
```

#### 패널별 구성 요소

```mermaid
graph TB
    subgraph "diskPanel"
        D1[lblDiskTitle: 디스크]
        D2[lblDiskValue: 67%<br/>큰 폰트로 중앙 표시]
    end

    subgraph "cpuPanel"
        C1[lblCpuTitle: CPU]
        C2[lblCpuValue: 15%]
        C3[cpuChart: 실시간 그래프]
    end

    subgraph "memoryPanel"
        M1[lblMemoryTitle: 메모리]
        M2[lblMemoryValue: 31%]
        M3[memoryChart: 실시간 그래프]
    end

    subgraph "downloadPanel"
        DN1[lblDownloadTitle: 다운로드 ↓]
        DN2[lblDownloadValue: 0.5Mbps]
        DN3[downloadChart: 실시간 그래프]
    end

    subgraph "uploadPanel"
        U1[lblUploadTitle: 업로드 ↑]
        U2[lblUploadValue: 0.1Mbps]
        U3[uploadChart: 실시간 그래프]
    end
```

#### 색상 코드

| 요소 | 색상 | RGB 값 |
|------|------|--------|
| CPU 차트 | 주황색 | (255, 180, 100) |
| 메모리 차트 | 보라색 | (200, 120, 220) |
| 다운로드 차트 | 파란색 | (100, 180, 255) |
| 업로드 차트 | 빨간색 | (255, 130, 130) |
| 디스크 텍스트 | 하늘색 | (100, 150, 200) |
| 배경색 | 연회색 | (240, 240, 240) |

---

## 6. 핵심 개념 설명

### 6.1 PerformanceCounter 클래스

Windows 성능 모니터링 API를 C#에서 사용할 수 있게 해주는 클래스입니다.

```csharp
// 생성자 파라미터
new PerformanceCounter(
    "카테고리명",    // 예: "Processor", "Memory", "Network Interface"
    "카운터명",      // 예: "% Processor Time", "Available MBytes"
    "인스턴스명"     // 예: "_Total", 네트워크 어댑터 이름
);

// 값 읽기
float value = counter.NextValue();  // 현재 값 반환
```

**주의사항:**
- 첫 번째 `NextValue()` 호출은 항상 0을 반환합니다.
- 정확한 값을 얻으려면 최소 1초 간격으로 호출해야 합니다.

### 6.2 LiveCharts 사용법

```csharp
// 1. 데이터 컬렉션 생성
ChartValues<ObservableValue> values = new ChartValues<ObservableValue>();

// 2. 시리즈 설정
chart.Series = new SeriesCollection
{
    new LineSeries
    {
        Values = values,           // 데이터 바인딩
        Fill = Brushes.Transparent, // 채우기 색상
        Stroke = new SolidColorBrush(color), // 선 색상
        StrokeThickness = 2,        // 선 두께
        PointGeometry = null        // 데이터 포인트 마커
    }
};

// 3. 축 설정
chart.AxisX.Add(new Axis { ShowLabels = false });
chart.AxisY.Add(new Axis { MinValue = 0, MaxValue = 100 });

// 4. 데이터 업데이트 (자동으로 차트 갱신됨)
values.RemoveAt(0);
values.Add(new ObservableValue(newValue));
```

### 6.3 튜플 반환 (C# 7.0+)

```csharp
// 메서드 정의
public (float upload, float download) GetNetworkSpeed()
{
    return (uploadMbps, downloadMbps);
}

// 메서드 호출 및 분해
var (upload, download) = systemMonitor.GetNetworkSpeed();
```

---

## 7. 개발 환경 설정

### 7.1 필수 NuGet 패키지

```xml
<!-- packages.config -->
<packages>
  <package id="LiveCharts" version="0.9.7" />
  <package id="LiveCharts.WinForms" version="0.9.7.1" />
  <package id="LiveCharts.Wpf" version="0.9.7" />
</packages>
```

### 7.2 필수 어셈블리 참조

```xml
<!-- csproj 파일 내 -->
<Reference Include="PresentationCore" />
<Reference Include="PresentationFramework" />
<Reference Include="System.Management" />
<Reference Include="System.Xaml" />
<Reference Include="WindowsBase" />
<Reference Include="WindowsFormsIntegration" />
```

### 7.3 프로젝트 빌드 방법

1. Visual Studio에서 솔루션 열기
2. 솔루션 탐색기에서 프로젝트 우클릭 → "NuGet 패키지 복원"
3. F5 또는 Ctrl+F5로 빌드 및 실행

---

## 8. 문제 해결 가이드

### 8.1 일반적인 오류

| 오류 | 원인 | 해결 방법 |
|------|------|----------|
| `ElementHost 형식을 찾을 수 없음` | WindowsFormsIntegration 참조 누락 | csproj에 참조 추가 |
| `GC.GetGCMemoryInfo() 오류` | .NET Framework 미지원 메서드 | WMI 방식으로 대체 |
| CPU/네트워크 값이 0 | 첫 호출 시 0 반환되는 특성 | Form_Load에서 미리 한 번 호출 |
| 차트가 표시되지 않음 | NuGet 패키지 누락 | 패키지 복원 실행 |

### 8.2 성능 최적화 팁

1. **총 메모리 캐싱**: `GetTotalMemoryMB()`는 값이 변하지 않으므로 캐싱
2. **예외 처리**: 모든 시스템 호출을 try-catch로 감싸 안정성 확보
3. **타이머 간격**: 1초(1000ms)가 적절한 균형점

---

## 9. 향후 개선 사항

### 9.1 기능 추가 제안
- [ ] 네트워크 어댑터 선택 기능
- [ ] 데이터 로깅 및 CSV 내보내기
- [ ] 알림 기능 (임계값 초과 시)
- [ ] 시스템 트레이 최소화
- [ ] 다크 모드 지원

### 9.2 코드 개선 제안
- [ ] MVVM 패턴 적용
- [ ] 비동기 데이터 수집 (async/await)
- [ ] 단위 테스트 추가
- [ ] 설정 파일 분리 (app.config)

---

## 10. 연락처 및 참고 자료

### 참고 문서
- [LiveCharts 공식 문서](https://lvcharts.net/)
- [PerformanceCounter 클래스 (Microsoft Docs)](https://docs.microsoft.com/ko-kr/dotnet/api/system.diagnostics.performancecounter)
- [WMI 쿼리 참조](https://docs.microsoft.com/ko-kr/windows/win32/wmisdk/wmi-start-page)

---

*문서 작성일: 2025년 12월*
*프로젝트 버전: 1.0*
