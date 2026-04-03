# PostgreSQL psql 경로 설정 스크립트
# 이 스크립트는 PostgreSQL의 psql.exe를 찾아서 PATH에 추가합니다.

Write-Host "PostgreSQL psql 경로 검색 중..." -ForegroundColor Cyan

# 가능한 PostgreSQL 설치 경로 목록
$possiblePaths = @(
    "C:\Program Files\PostgreSQL",
    "C:\Program Files (x86)\PostgreSQL",
    "$env:LOCALAPPDATA\Programs\PostgreSQL",
    "$env:ProgramFiles\PostgreSQL"
)

$psqlPath = $null
$postgresVersion = $null

# PostgreSQL 설치 경로 찾기
foreach ($basePath in $possiblePaths) {
    if (Test-Path $basePath) {
        $versions = Get-ChildItem -Path $basePath -Directory -ErrorAction SilentlyContinue
        foreach ($version in $versions) {
            $binPath = Join-Path $version.FullName "bin\psql.exe"
            if (Test-Path $binPath) {
                $psqlPath = $binPath
                $postgresVersion = $version.Name
                Write-Host "PostgreSQL 발견: $($version.FullName)" -ForegroundColor Green
                break
            }
        }
        if ($psqlPath) { break }
    }
}

# psql.exe를 찾지 못한 경우
if (-not $psqlPath) {
    Write-Host "`nPostgreSQL이 설치되어 있지 않거나 psql.exe를 찾을 수 없습니다." -ForegroundColor Red
    Write-Host "`n해결 방법:" -ForegroundColor Yellow
    Write-Host "1. PostgreSQL을 설치하세요: https://www.postgresql.org/download/windows/" -ForegroundColor White
    Write-Host "2. 또는 PostgreSQL이 다른 경로에 설치되어 있다면, 해당 경로를 알려주세요." -ForegroundColor White
    Write-Host "`n임시 해결책: PostgreSQL의 bin 폴더 경로를 직접 지정하여 실행할 수 있습니다." -ForegroundColor Yellow
    Write-Host "예: & 'C:\Program Files\PostgreSQL\15\bin\psql.exe' -U postgres" -ForegroundColor Cyan
    exit 1
}

# bin 폴더 경로 추출
$binFolder = Split-Path $psqlPath -Parent
Write-Host "`npsql.exe 경로: $psqlPath" -ForegroundColor Green
Write-Host "bin 폴더: $binFolder" -ForegroundColor Green

# 현재 세션의 PATH에 추가
$currentPath = $env:Path
if ($currentPath -notlike "*$binFolder*") {
    $env:Path = "$binFolder;$currentPath"
    Write-Host "`n현재 PowerShell 세션의 PATH에 추가되었습니다." -ForegroundColor Green
    Write-Host "이 세션에서만 유효합니다. 새 PowerShell 창을 열면 다시 설정해야 합니다." -ForegroundColor Yellow
} else {
    Write-Host "`n이미 PATH에 포함되어 있습니다." -ForegroundColor Green
}

# 영구적으로 PATH에 추가할지 물어보기
Write-Host "`n영구적으로 시스템 PATH에 추가하시겠습니까? (Y/N)" -ForegroundColor Yellow
$response = Read-Host

if ($response -eq 'Y' -or $response -eq 'y') {
    try {
        $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
        if ($userPath -notlike "*$binFolder*") {
            [Environment]::SetEnvironmentVariable("Path", "$userPath;$binFolder", "User")
            Write-Host "`n시스템 PATH에 영구적으로 추가되었습니다!" -ForegroundColor Green
            Write-Host "새 PowerShell 창을 열면 자동으로 적용됩니다." -ForegroundColor Green
        } else {
            Write-Host "`n이미 시스템 PATH에 포함되어 있습니다." -ForegroundColor Green
        }
    } catch {
        Write-Host "`n오류: PATH 설정에 실패했습니다. 관리자 권한이 필요할 수 있습니다." -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
    }
}

# 테스트
Write-Host "`npsql 테스트 중..." -ForegroundColor Cyan
try {
    $psqlVersion = & psql --version 2>&1
    Write-Host "성공! psql이 정상적으로 작동합니다." -ForegroundColor Green
    Write-Host $psqlVersion -ForegroundColor White
} catch {
    Write-Host "경고: psql 실행 테스트에 실패했습니다. 새 PowerShell 창을 열어보세요." -ForegroundColor Yellow
}

Write-Host "`n완료!" -ForegroundColor Green




