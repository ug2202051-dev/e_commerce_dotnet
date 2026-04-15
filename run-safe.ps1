$ErrorActionPreference = 'Stop'

$src = Split-Path -Parent $MyInvocation.MyCommand.Path
$dst = Join-Path $env:LOCALAPPDATA 'ShopXS-run'

New-Item -ItemType Directory -Path $dst -Force | Out-Null

# Copy source to a safe local path (App Control blocks execution from source path)
robocopy $src $dst /E /XD bin obj .git .vs .vscode | Out-Null

Set-Location $dst

dotnet restore .\ShopXS.csproj
dotnet build .\ShopXS.csproj
dotnet .\bin\Debug\net10.0\ShopXS.dll