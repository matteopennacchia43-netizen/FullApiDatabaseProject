$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host "FULL API DATABASE PROJECT - API BUILD" -ForegroundColor Cyan
dotnet restore ".\src\FullApiDatabaseProject.Api\FullApiDatabaseProject.Api.csproj"
dotnet build ".\src\FullApiDatabaseProject.Api\FullApiDatabaseProject.Api.csproj" -c Release
Write-Host "API build completed." -ForegroundColor Green
