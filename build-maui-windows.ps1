$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host "FULL API DATABASE PROJECT - MAUI BLAZOR WINDOWS BUILD" -ForegroundColor Cyan
Write-Host "If you see a workload error, run: dotnet workload install maui" -ForegroundColor Yellow
dotnet restore ".\src\FullApiDatabaseProject.MauiBlazor\FullApiDatabaseProject.MauiBlazor.csproj"
dotnet build ".\src\FullApiDatabaseProject.MauiBlazor\FullApiDatabaseProject.MauiBlazor.csproj" -c Debug -f net8.0-windows10.0.19041.0
Write-Host "MAUI Blazor Windows build completed." -ForegroundColor Green
