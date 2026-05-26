# One-time install: publishes ToDoList to your user folder and starts it at login.
# Run from PowerShell:  .\install.ps1
#Requires -Version 5.1
param(
    [switch]$NoStartup,
    [switch]$NoDesktopShortcut
)

$ErrorActionPreference = "Stop"

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) {
    Write-Host ".NET 8 SDK is required to install. Download: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    exit 1
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$installDir = Join-Path $env:LOCALAPPDATA "Programs\ToDoList"
$exePath = Join-Path $installDir "ToDoList.exe"
$runKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"

Write-Host "Installing To Do List..." -ForegroundColor Cyan
Write-Host "  Target: $installDir"
Write-Host ""

Get-Process -Name "ToDoList" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500

Set-Location $root
Write-Host "Publishing app (first install may take a minute)..." -ForegroundColor Gray

dotnet publish "$root\ToDoList\ToDoList.csproj" `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:PublishTrimmed=false `
    -o $installDir

if ($LASTEXITCODE -ne 0) {
    Write-Host "Publish failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

if (-not (Test-Path $exePath)) {
    Write-Host "Expected executable not found: $exePath" -ForegroundColor Red
    exit 1
}

if (-not $NoStartup) {
    Set-ItemProperty -Path $runKey -Name "ToDoList" -Value "`"$exePath`""
    Write-Host "Registered: start automatically when you log in." -ForegroundColor Green
} else {
    Remove-ItemProperty -Path $runKey -Name "ToDoList" -ErrorAction SilentlyContinue
}

if (-not $NoDesktopShortcut) {
    $desktop = [Environment]::GetFolderPath("Desktop")
    $shortcutPath = Join-Path $desktop "To Do List.lnk"
    $shell = New-Object -ComObject WScript.Shell
    $shortcut = $shell.CreateShortcut($shortcutPath)
    $shortcut.TargetPath = $exePath
    $shortcut.WorkingDirectory = $installDir
    $shortcut.Description = "To Do List"
    $shortcut.Save()
    [System.Runtime.InteropServices.Marshal]::ReleaseComObject($shell) | Out-Null
    Write-Host "Desktop shortcut created." -ForegroundColor Green
}

Write-Host ""
Write-Host "Installation complete." -ForegroundColor Green
Write-Host ""
Write-Host "  Run anytime:     $exePath"
Write-Host "  Or use shortcut: To Do List (on Desktop)"
Write-Host "  Your tasks/data: $env:LOCALAPPDATA\ToDoList"
Write-Host ""
Write-Host "After login, the app starts by itself. You do not need to build from the project folder again."
Write-Host "To update later, run .\install.ps1 again from this project folder."
Write-Host ""

$startNow = Read-Host "Start To Do List now? (Y/n)"
if ($startNow -ne "n" -and $startNow -ne "N") {
    Start-Process $exePath
}
