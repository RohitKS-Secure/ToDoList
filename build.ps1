# Build ToDoList (requires .NET 8 SDK)
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) {
    Write-Host ".NET SDK not found. Install from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    exit 1
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root
dotnet restore ToDoList.sln
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
dotnet build ToDoList.sln -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host ""
Write-Host "Built:" -ForegroundColor Green
Write-Host "  $root\ToDoList\bin\Release\net8.0-windows\ToDoList.exe"
