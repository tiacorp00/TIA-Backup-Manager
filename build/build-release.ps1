# Build portable ZIP + Windows installer into ../releases
$ErrorActionPreference = 'Stop'
$BuildRoot = $PSScriptRoot
$RepoRoot = Split-Path $BuildRoot -Parent

$AppRoot = Join-Path $RepoRoot 'app'
if (-not (Test-Path -LiteralPath (Join-Path $AppRoot 'version.json'))) { throw 'Folder app (with version.json) not found.' }

$ReleaseRoot = Join-Path $RepoRoot 'releases'
$RelPortable = Join-Path $ReleaseRoot 'portable'
$RelSetup = Join-Path $ReleaseRoot 'setup'

$StagingDir = Join-Path $BuildRoot 'dist\portable'
$AppExeName = 'TIA Backup.exe'
$OutZip = Join-Path $RelPortable 'TIA Backup portable.zip'
$OutSetup = Join-Path $RelSetup 'TIA Backup Setup.exe'
$Iscc = 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'

Write-Host '=== TIA Backup release build ===' -ForegroundColor Cyan

$VerJsonPath = Join-Path $AppRoot 'version.json'
$VerRaw = Get-Content -LiteralPath $VerJsonPath -Raw -Encoding UTF8
if ($VerRaw -notmatch '"version"\s*:\s*"(\d+\.\d+\.\d+)"') {
    throw 'Bad version in version.json'
}
$AppVersion = $Matches[1]
Write-Host ("Version: {0}" -f $AppVersion) -ForegroundColor Cyan
Write-Host ("App:     {0}" -f $AppRoot)
Write-Host ("Release: {0}" -f $ReleaseRoot)
Write-Host ("Portable dir: {0}" -f $RelPortable)
Write-Host ("Setup dir:    {0}" -f $RelSetup)
Write-Host ''

New-Item -ItemType Directory -Force -Path $RelPortable, $RelSetup | Out-Null

Write-Host 'Building app ...' -ForegroundColor Yellow
& (Join-Path $BuildRoot 'build-app.ps1') -AppRoot $AppRoot
if ($LASTEXITCODE -ne 0) { throw 'App compile failed' }

Write-Host 'Staging portable package (no data/) ...' -ForegroundColor Yellow
$BuildDist = Join-Path $BuildRoot 'dist'
if (Test-Path $BuildDist) { Remove-Item $BuildDist -Recurse -Force }
New-Item -ItemType Directory -Force -Path $StagingDir | Out-Null

$IncludeFiles = @($AppExeName, 'version.json', 'LICENSE')
$IncludeDirs = @('branding', 'legal')

foreach ($f in $IncludeFiles) {
    $src = Join-Path $AppRoot $f
    if (Test-Path -LiteralPath $src) {
        Copy-Item -LiteralPath $src -Destination (Join-Path $StagingDir $f) -Force
    } else {
        Write-Warning ("Skip missing file: {0}" -f $f)
    }
}
foreach ($d in $IncludeDirs) {
    $src = Join-Path $AppRoot $d
    if (Test-Path -LiteralPath $src) {
        Copy-Item -LiteralPath $src -Destination (Join-Path $StagingDir $d) -Recurse -Force
    }
}

foreach ($bad in @('data', '.git')) {
    $p = Join-Path $StagingDir $bad
    if (Test-Path $p) { Remove-Item $p -Recurse -Force }
}

if (Test-Path $OutZip) { Remove-Item $OutZip -Force }
Write-Host ("Creating {0} ..." -f $OutZip) -ForegroundColor Yellow
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($StagingDir, $OutZip)
Write-Host 'Portable ZIP ready' -ForegroundColor Green

$IssTemplate = Join-Path $BuildRoot 'installer\tia-backup.iss'
$IssBuilt = Join-Path $BuildRoot 'dist\tia-backup.iss'
if (-not (Test-Path -LiteralPath $IssTemplate)) { throw 'Missing installer\tia-backup.iss' }
$iss = Get-Content -LiteralPath $IssTemplate -Raw -Encoding UTF8
$iss = $iss -replace '#define MyAppVersion ".*?"', ("#define MyAppVersion `"{0}`"" -f $AppVersion)
[System.IO.File]::WriteAllText($IssBuilt, $iss, (New-Object System.Text.UTF8Encoding $false))

if (-not (Test-Path -LiteralPath $Iscc)) {
    Write-Warning 'Inno Setup 6 not found - skipping installer. Portable ZIP is ready.'
} else {
    Write-Host 'Building installer ...' -ForegroundColor Yellow
    & $Iscc $IssBuilt
    if ($LASTEXITCODE -ne 0) { throw 'Inno Setup failed' }
    $builtSetup = Join-Path $BuildRoot 'dist\TIA Backup Setup.exe'
    if (-not (Test-Path -LiteralPath $builtSetup)) {
        throw 'Installer EXE not produced'
    }
    Copy-Item -LiteralPath $builtSetup -Destination $OutSetup -Force
    Write-Host ("Installer: {0}" -f $OutSetup) -ForegroundColor Green
}

Write-Host ''
Write-Host 'Done.' -ForegroundColor Green
Write-Host ("  Portable: {0}" -f $OutZip)
if (Test-Path $OutSetup) { Write-Host ("  Setup:    {0}" -f $OutSetup) }
