using System.Collections.ObjectModel;
using System.Diagnostics;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace SystemMonitorNet8;

public partial class Form1 : Form
{
    private readonly SystemMonitor systemMonitor;
    private readonly ObservableCollection<ObservableValue> cpuValues;
    private readonly ObservableCollection<ObservableValue> memoryValues;
    private readonly ObservableCollection<ObservableValue> downloadValues;
    private readonly ObservableCollection<ObservableValue> uploadValues;
    private readonly System.Windows.Forms.Timer updateTimer;
    private const int MaxDataPoints = 60;

    // 차트 컨트롤
    private CartesianChart cpuChart = null!;
    private CartesianChart memoryChart = null!;
    private CartesianChart downloadChart = null!;
    private CartesianChart uploadChart = null!;

    // 라벨
    private Label lblCpuValue = null!;
    private Label lblMemoryValue = null!;
    private Label lblDiskValue = null!;
    private Label lblDownloadValue = null!;
    private Label lblUploadValue = null!;

    public Form1()
    {
        systemMonitor = new SystemMonitor();

        // 데이터 컬렉션 초기화
        cpuValues = new ObservableCollection<ObservableValue>(
            Enumerable.Range(0, MaxDataPoints).Select(_ => new ObservableValue(0)));
        memoryValues = new ObservableCollection<ObservableValue>(
            Enumerable.Range(0, MaxDataPoints).Select(_ => new ObservableValue(0)));
        downloadValues = new ObservableCollection<ObservableValue>(
            Enumerable.Range(0, MaxDataPoints).Select(_ => new ObservableValue(0)));
        uploadValues = new ObservableCollection<ObservableValue>(
            Enumerable.Range(0, MaxDataPoints).Select(_ => new ObservableValue(0)));

        InitializeComponent();
        InitializeCharts();

        // 타이머 설정
        updateTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        updateTimer.Tick += UpdateTimer_Tick;
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form 설정
        Text = "시스템 모니터 (LiveCharts2)";
        ClientSize = new Size(1400, 300);
        BackColor = Color.FromArgb(240, 240, 240);

        // 타이틀
        var lblTitle = new Label
        {
            Text = "사용량 및 서버 상태",
            Font = new Font("맑은 고딕", 14F, FontStyle.Bold),
            Location = new Point(28, 20),
            AutoSize = true
        };
        Controls.Add(lblTitle);

        // 디스크 패널
        var diskPanel = CreatePanel(28, 60, 150, 200);
        var lblDiskTitle = CreateTitleLabel("디스크", 15, 15);
        lblDiskValue = new Label
        {
            Text = "0%",
            Font = new Font("맑은 고딕", 36F, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 150, 200),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        diskPanel.Controls.Add(lblDiskValue);
        diskPanel.Controls.Add(lblDiskTitle);
        Controls.Add(diskPanel);

        // CPU 패널
        var cpuPanel = CreatePanel(198, 60, 280, 200);
        var lblCpuTitle = CreateTitleLabel("CPU", 15, 15);
        lblCpuValue = CreateValueLabel("0%", Color.FromArgb(255, 180, 100), 220, 15);
        cpuChart = CreateChart();
        cpuChart.Location = new Point(10, 40);
        cpuChart.Size = new Size(260, 150);
        cpuPanel.Controls.Add(cpuChart);
        cpuPanel.Controls.Add(lblCpuValue);
        cpuPanel.Controls.Add(lblCpuTitle);
        Controls.Add(cpuPanel);

        // 메모리 패널
        var memoryPanel = CreatePanel(498, 60, 280, 200);
        var lblMemoryTitle = CreateTitleLabel("메모리", 15, 15);
        lblMemoryValue = CreateValueLabel("0%", Color.FromArgb(200, 120, 220), 220, 15);
        memoryChart = CreateChart();
        memoryChart.Location = new Point(10, 40);
        memoryChart.Size = new Size(260, 150);
        memoryPanel.Controls.Add(memoryChart);
        memoryPanel.Controls.Add(lblMemoryValue);
        memoryPanel.Controls.Add(lblMemoryTitle);
        Controls.Add(memoryPanel);

        // 다운로드 패널
        var downloadPanel = CreatePanel(798, 60, 280, 200);
        var lblDownloadTitle = CreateTitleLabel("다운로드 ↓", 15, 15);
        lblDownloadValue = CreateValueLabel("0.0Mbps", Color.FromArgb(100, 180, 255), 190, 15);
        downloadChart = CreateChart();
        downloadChart.Location = new Point(10, 40);
        downloadChart.Size = new Size(260, 150);
        downloadPanel.Controls.Add(downloadChart);
        downloadPanel.Controls.Add(lblDownloadValue);
        downloadPanel.Controls.Add(lblDownloadTitle);
        Controls.Add(downloadPanel);

        // 업로드 패널
        var uploadPanel = CreatePanel(1098, 60, 280, 200);
        var lblUploadTitle = CreateTitleLabel("업로드 ↑", 15, 15);
        lblUploadValue = CreateValueLabel("0.0Mbps", Color.FromArgb(255, 130, 130), 190, 15);
        uploadChart = CreateChart();
        uploadChart.Location = new Point(10, 40);
        uploadChart.Size = new Size(260, 150);
        uploadPanel.Controls.Add(uploadChart);
        uploadPanel.Controls.Add(lblUploadValue);
        uploadPanel.Controls.Add(lblUploadTitle);
        Controls.Add(uploadPanel);

        ResumeLayout(false);
    }

    private static Panel CreatePanel(int x, int y, int width, int height)
    {
        return new Panel
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            BackColor = Color.White
        };
    }

    private static Label CreateTitleLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Font = new Font("맑은 고딕", 10F),
            ForeColor = Color.Gray,
            Location = new Point(x, y),
            AutoSize = true
        };
    }

    private static Label CreateValueLabel(string text, Color color, int x, int y)
    {
        return new Label
        {
            Text = text,
            Font = new Font("맑은 고딕", 9F),
            ForeColor = color,
            Location = new Point(x, y),
            AutoSize = true
        };
    }

    private static CartesianChart CreateChart()
    {
        return new CartesianChart
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
    }

    private void InitializeCharts()
    {
        // CPU 차트
        cpuChart.Series = new ISeries[]
        {
            new LineSeries<ObservableValue>
            {
                Values = cpuValues,
                Fill = null,
                Stroke = new SolidColorPaint(SKColors.Orange) { StrokeThickness = 2 },
                GeometryFill = null,
                GeometryStroke = null
            }
        };
        cpuChart.XAxes = new[] { new Axis { IsVisible = false } };
        cpuChart.YAxes = new[] { new Axis { MinLimit = 0, MaxLimit = 100, IsVisible = false } };
        cpuChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Hidden;

        // 메모리 차트
        memoryChart.Series = new ISeries[]
        {
            new LineSeries<ObservableValue>
            {
                Values = memoryValues,
                Fill = null,
                Stroke = new SolidColorPaint(new SKColor(200, 120, 220)) { StrokeThickness = 2 },
                GeometryFill = null,
                GeometryStroke = null
            }
        };
        memoryChart.XAxes = new[] { new Axis { IsVisible = false } };
        memoryChart.YAxes = new[] { new Axis { MinLimit = 0, MaxLimit = 100, IsVisible = false } };
        memoryChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Hidden;

        // 다운로드 차트
        downloadChart.Series = new ISeries[]
        {
            new LineSeries<ObservableValue>
            {
                Values = downloadValues,
                Fill = null,
                Stroke = new SolidColorPaint(new SKColor(100, 180, 255)) { StrokeThickness = 2 },
                GeometryFill = null,
                GeometryStroke = null
            }
        };
        downloadChart.XAxes = new[] { new Axis { IsVisible = false } };
        downloadChart.YAxes = new[] { new Axis { MinLimit = 0, MaxLimit = 10, IsVisible = false } };
        downloadChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Hidden;

        // 업로드 차트
        uploadChart.Series = new ISeries[]
        {
            new LineSeries<ObservableValue>
            {
                Values = uploadValues,
                Fill = null,
                Stroke = new SolidColorPaint(new SKColor(255, 130, 130)) { StrokeThickness = 2 },
                GeometryFill = null,
                GeometryStroke = null
            }
        };
        uploadChart.XAxes = new[] { new Axis { IsVisible = false } };
        uploadChart.YAxes = new[] { new Axis { MinLimit = 0, MaxLimit = 10, IsVisible = false } };
        uploadChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Hidden;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // 초기 값 읽기 (첫 호출은 0 반환)
        systemMonitor.GetCpuUsage();
        systemMonitor.GetNetworkSpeed();
        updateTimer.Start();
    }

    private void UpdateTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            // CPU 업데이트
            float cpuUsage = systemMonitor.GetCpuUsage();
            cpuValues.RemoveAt(0);
            cpuValues.Add(new ObservableValue(cpuUsage));
            lblCpuValue.Text = $"{cpuUsage:F0}%";

            // 메모리 업데이트
            float memoryUsage = systemMonitor.GetMemoryUsage();
            memoryValues.RemoveAt(0);
            memoryValues.Add(new ObservableValue(memoryUsage));
            lblMemoryValue.Text = $"{memoryUsage:F0}%";

            // 디스크 업데이트
            float diskUsage = systemMonitor.GetDiskUsage();
            lblDiskValue.Text = $"{diskUsage:F0}%";

            // 네트워크 업데이트
            var (upload, download) = systemMonitor.GetNetworkSpeed();

            downloadValues.RemoveAt(0);
            downloadValues.Add(new ObservableValue(download));
            lblDownloadValue.Text = $"{download:F1}Mbps";

            uploadValues.RemoveAt(0);
            uploadValues.Add(new ObservableValue(upload));
            lblUploadValue.Text = $"{upload:F1}Mbps";

            // Y축 동적 조정
            UpdateYAxisMax(downloadChart, downloadValues);
            UpdateYAxisMax(uploadChart, uploadValues);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Update error: {ex.Message}");
        }
    }

    private static void UpdateYAxisMax(CartesianChart chart, ObservableCollection<ObservableValue> values)
    {
        double maxValue = values.Max(v => v.Value ?? 0);
        if (chart.YAxes.FirstOrDefault() is Axis yAxis)
        {
            yAxis.MaxLimit = Math.Max(10, Math.Ceiling(maxValue / 10) * 10);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Form1_Load(this, e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        updateTimer.Stop();
        systemMonitor.Dispose();
        base.OnFormClosing(e);
    }
}
