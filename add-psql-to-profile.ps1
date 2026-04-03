# PowerShell 프로필에 PostgreSQL PATH 추가 스크립트
# 이 스크립트는 PowerShell 프로필에 PostgreSQL bin 경로를 추가하여
# 모든 PowerShell 세션에서 자동으로 psql을 사용할 수 있게 합니다.

$postgresPath = "C:\Program Files\PostgreSQL\18\bin"

# PowerShell 프로필 경로 확인
$profilePath = $PROFILE.CurrentUserAllHosts

# 프로필 디렉토리가 없으면 생성
$profileDir = Split-Path $profilePath -Parent
if (-not (Test-Path $profileDir)) {
    New-Item -ItemType Directory -Path $profileDir -Force | Out-Null
    Write-Host "프로필 디렉토리 생성: $profileDir" -ForegroundColor Green
}

# 프로필 파일이 없으면 생성
if (-not (Test-Path $profilePath)) {
    New-Item -ItemType File -Path $profilePath -Force | Out-Null
    Write-Host "프로필 파일 생성: $profilePath" -ForegroundColor Green
}

# 이미 추가되어 있는지 확인
$profileContent = Get-Content $profilePath -ErrorAction SilentlyContinue
$pathToAdd = "`$env:Path = `"$postgresPath;`" + `$env:Path"

if ($profileContent -like "*$postgresPath*") {
    Write-Host "이미 PowerShell 프로필에 PostgreSQL 경로가 추가되어 있습니다." -ForegroundColor Yellow
} else {
    # 프로필에 추가
    Add-Content -Path $profilePath -Value "`n# PostgreSQL psql 경로 추가"
    Add-Content -Path $profilePath -Value "if (`$env:Path -notlike '*$postgresPath*') {"
    Add-Content -Path $profilePath -Value "    `$env:Path = `"$postgresPath;`" + `$env:Path"
    Add-Content -Path $profilePath -Value "}"
    Write-Host "PowerShell 프로필에 PostgreSQL 경로가 추가되었습니다!" -ForegroundColor Green
    Write-Host "프로필 경로: $profilePath" -ForegroundColor Cyan
    Write-Host "`n새 PowerShell 창을 열면 자동으로 적용됩니다." -ForegroundColor Yellow
    Write-Host "또는 다음 명령어로 현재 세션에 적용할 수 있습니다:" -ForegroundColor Yellow
    Write-Host ". `$PROFILE" -ForegroundColor Cyan
}




