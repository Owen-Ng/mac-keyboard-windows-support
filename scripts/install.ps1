# Builds Mac Keys and installs it to %LOCALAPPDATA%\Programs\MacKeys, then starts it.
# Re-run after pulling changes to update. "Start at login" (tray menu) points at the installed copy.

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$target = Join-Path $env:LOCALAPPDATA 'Programs\MacKeys'
$dotnet = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
$publish = Join-Path $repo 'artifacts\publish'

Write-Host 'Building release...'
& $dotnet publish (Join-Path $repo 'src\MacKeys.App') -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
    -o $publish --nologo
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

Write-Host 'Stopping any running copy...'
Get-Process -Name MacKeys -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 500

Write-Host "Installing to $target..."
New-Item -ItemType Directory -Force -Path $target | Out-Null
Copy-Item (Join-Path $publish 'MacKeys.exe') $target -Force

Start-Process (Join-Path $target 'MacKeys.exe')
Write-Host 'Mac Keys is running. Right-click the tray icon and choose "Start with Windows" so it starts with Windows.'
