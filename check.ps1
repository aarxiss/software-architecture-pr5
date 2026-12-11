# Запускає консольну програму перевірок Domain та SQLite. Сервер API не потрібен.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
# На іншому комп'ютері без локальної .tools потрібен установлений .NET 10 SDK.
$dotnetExe = if (Test-Path '.tools/dotnet/dotnet.exe') { Join-Path $PSScriptRoot '.tools/dotnet/dotnet.exe' } else { 'dotnet' }
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.dotnet-home'
$env:NUGET_PACKAGES = Join-Path $PSScriptRoot '.nuget/packages'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
& $dotnetExe run --project tests/CourseDemo.Checks
exit $LASTEXITCODE
