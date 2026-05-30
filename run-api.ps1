$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host "Starting API at http://localhost:5168" -ForegroundColor Green
dotnet run --project ".\src\FullApiDatabaseProject.Api\FullApiDatabaseProject.Api.csproj" --launch-profile http
