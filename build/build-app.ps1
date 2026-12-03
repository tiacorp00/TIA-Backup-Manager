# Builds "TIA Backup.exe" into the Рабочая folder.
param([string]$AppRoot)

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12

$BuildRoot = $PSScriptRoot
$RepoRoot = Split-Path $BuildRoot -Parent
if (-not $AppRoot) {
    $AppRoot = Join-Path $RepoRoot 'app'
}
if (-not (Test-Path -LiteralPath (Join-Path $AppRoot 'version.json'))) {
    throw 'Folder app (with version.json) not found.'
}

$ToolsDir = Join-Path $BuildRoot 'tools'
$SourceDir = Join-Path $ToolsDir 'app'
$BrandDir = Join-Path $AppRoot 'branding'
$Csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$AppExeName = 'TIA Backup.exe'
$AppExe = Join-Path $AppRoot $AppExeName

if (-not (Test-Path -LiteralPath $Csc)) { throw ("csc.exe not found: {0}" -f $Csc) }

$VerJsonPath = Join-Path $AppRoot 'version.json'
$VerRaw = Get-Content -LiteralPath $VerJsonPath -Raw -Encoding UTF8
if ($VerRaw -notmatch '"version"\s*:\s*"(\d+\.\d+\.\d+)"') {
    throw ("Bad version in version.json (expected like 1.0.0)")
}
$AppVersion = $Matches[1]
$AppVersionFile = $AppVersion + '.0'
Write-Host ("Building {0} v{1}" -f $AppExeName, $AppVersion) -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $BrandDir | Out-Null

# --- Icon ---
$Png = Join-Path $BrandDir 'app.png'
$Ico = Join-Path $BrandDir 'app.ico'
if (-not (Test-Path -LiteralPath $Png)) {
    Write-Host 'Creating branding\app.png ...' -ForegroundColor Yellow
    $MakeIconExe = Join-Path $ToolsDir 'MakeIcon.exe'
    & $Csc /nologo /target:exe /r:System.Drawing.dll /out:$MakeIconExe (Join-Path $ToolsDir 'MakeIcon.cs')
    if ($LASTEXITCODE -ne 0) { throw 'MakeIcon compile failed' }
    & $MakeIconExe $Png
    if ($LASTEXITCODE -ne 0) { throw 'MakeIcon failed' }
}

Write-Host 'Building app.ico ...' -ForegroundColor Yellow
$PngToIcoExe = Join-Path $ToolsDir 'PngToIco.exe'
& $Csc /nologo /target:exe /r:System.Drawing.dll /out:$PngToIcoExe (Join-Path $ToolsDir 'PngToIco.cs')
if ($LASTEXITCODE -ne 0) { throw 'PngToIco compile failed' }
& $PngToIcoExe $Png $Ico
if ($LASTEXITCODE -ne 0) { throw 'ICO convert failed' }

# --- Assembly info ---
$AsmInfo = Join-Path $ToolsDir 'AssemblyInfo.cs'
$asm = @"
using System.Reflection;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("TIA Backup")]
[assembly: AssemblyProduct("TIA Backup")]
[assembly: AssemblyCompany("TIA Corporation Global Technology Systems")]
[assembly: AssemblyCopyright("Copyright \u00A9 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich")]
[assembly: AssemblyDescription("TIA Backup - local folder backup utility for Windows")]
[assembly: AssemblyVersion("$AppVersionFile")]
[assembly: AssemblyFileVersion("$AppVersionFile")]
[assembly: AssemblyInformationalVersion("$AppVersion")]
[assembly: ComVisible(false)]
"@
[System.IO.File]::WriteAllText($AsmInfo, $asm, (New-Object System.Text.UTF8Encoding $false))

$Sources = @(Get-ChildItem -LiteralPath $SourceDir -Filter '*.cs' | ForEach-Object { $_.FullName }) + @($AsmInfo)
$Refs = @(
    'System.dll',
    'System.Core.dll',
    'System.Drawing.dll',
    'System.Windows.Forms.dll',
    'System.Web.Extensions.dll'
)
$CscArgs = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/codepage:65001',
    ("/win32icon:" + $Ico),
    ("/win32manifest:" + (Join-Path $SourceDir 'app.manifest')),
    ("/out:" + $AppExe)
) + ($Refs | ForEach-Object { "/r:" + $_ }) + $Sources

Write-Host 'Compiling ...' -ForegroundColor Yellow
& $Csc @CscArgs
if ($LASTEXITCODE -ne 0) {
    throw 'Compile failed. Close TIA Backup if it is running and try again.'
}

Write-Host ("{0} ready: {1}" -f $AppExeName, $AppExe) -ForegroundColor Green
