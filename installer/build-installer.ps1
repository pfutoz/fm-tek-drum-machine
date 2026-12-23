param(
    [switch]$SkipPublish
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

if (-not $SkipPublish) {
    Write-Host "Publishing self-contained Release build (win-x64)..." -ForegroundColor Cyan
    dotnet publish src/FmDrumMachine.App/FmDrumMachine.App.csproj `
        -c Release `
        -r win-x64 `
        --self-contained true `
        -p:PublishReadyToRun=true `
        -o publish/win-x64
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }
}

$isccCandidates = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
    'C:\Program Files\Inno Setup 6\ISCC.exe'
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    throw "Inno Setup 6 (ISCC.exe) not found. Install via: winget install JRSoftware.InnoSetup"
}

Write-Host "Compiling installer with Inno Setup..." -ForegroundColor Cyan
& $iscc "installer\FmDrumMachine.iss"
if ($LASTEXITCODE -ne 0) { throw "ISCC compilation failed." }

Write-Host "`nInstaller created successfully:" -ForegroundColor Green
Get-ChildItem dist\FM-TEK-Setup-*.exe | Select-Object FullName, Length, LastWriteTime
