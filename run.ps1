# Запускає WebApi з кореня проєкту. Залишайте термінал відкритим; Ctrl+C зупиняє сервер.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
# Спочатку шукаємо SDK у проєкті, інакше використовуємо встановлений системний dotnet.
$dotnetExe = if (Test-Path '.tools/dotnet/dotnet.exe') { Join-Path $PSScriptRoot '.tools/dotnet/dotnet.exe' } else { 'dotnet' }
# Службові файли CLI й кеш пакетів складаємо в локальні папки, які виключені з Git.
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.dotnet-home'
$env:NUGET_PACKAGES = Join-Path $PSScriptRoot '.nuget/packages'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
& $dotnetExe run --project src/CourseDemo.WebApi -- --urls http://localhost:5080
exit $LASTEXITCODE
