$ErrorActionPreference = "Stop"

Set-Location -Path "$PSScriptRoot\KeySwitchWidgetCs"

dotnet --info | Out-Host

dotnet restore

# EXE 아이콘(app.ico)이 없으면 자동 생성
if (-not (Test-Path ".\\Resources\\app.ico")) {
  dotnet run --project .\\IconGen\\IconGen.csproj -- ..\\Resources\\app.ico
}

dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true /p:SelfContained=true

Write-Host ""
Write-Host "완료:"
Write-Host "KeySwitchWidgetCs\\bin\\Release\\net8.0-windows\\win-x64\\publish\\KeySwitchWidget.exe"


