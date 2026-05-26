# Removes installed To Do List from your system (not the project source code).
#Requires -Version 5.1
$ErrorActionPreference = "Stop"

$installDir = Join-Path $env:LOCALAPPDATA "Programs\ToDoList"
$runKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
$desktopShortcut = Join-Path ([Environment]::GetFolderPath("Desktop")) "To Do List.lnk"

Write-Host "Uninstalling To Do List..." -ForegroundColor Cyan

Get-Process -Name "ToDoList" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500

Remove-ItemProperty -Path $runKey -Name "ToDoList" -ErrorAction SilentlyContinue

if (Test-Path $desktopShortcut) {
    Remove-Item $desktopShortcut -Force
}

if (Test-Path $installDir) {
    Remove-Item $installDir -Recurse -Force
    Write-Host "Removed: $installDir" -ForegroundColor Green
}

Write-Host ""
Write-Host "App removed. Your task data was kept at:" -ForegroundColor Yellow
Write-Host "  $env:LOCALAPPDATA\ToDoList"
Write-Host "(Delete that folder manually if you want to remove all tasks and history.)"
