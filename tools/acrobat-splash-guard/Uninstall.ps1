# Remove the per-user Acrobat Splash Guard: process, old sign-in entry, launchers, files and log.
$ErrorActionPreference = 'Stop'
$name = 'AcrobatSplashGuard'

Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 300

$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
if (Test-Path -LiteralPath $runKey) {
    Remove-ItemProperty -LiteralPath $runKey -Name $name -ErrorAction SilentlyContinue
}

$shortcutName = 'Adobe Acrobat (Guarded).lnk'
$shortcutPaths = @(
    (Join-Path ([Environment]::GetFolderPath('Desktop')) $shortcutName),
    (Join-Path ([Environment]::GetFolderPath('Programs')) $shortcutName)
)
foreach ($shortcutPath in $shortcutPaths) {
    if (Test-Path -LiteralPath $shortcutPath) {
        Remove-Item -LiteralPath $shortcutPath -Force
    }
}

$installDir = Join-Path $env:LOCALAPPDATA "Programs\$name"
if (Test-Path -LiteralPath $installDir) {
    Remove-Item -LiteralPath $installDir -Recurse -Force
}
$logDir = Join-Path $env:LOCALAPPDATA $name
if (Test-Path -LiteralPath $logDir) {
    Remove-Item -LiteralPath $logDir -Recurse -Force
}

Write-Host "Removed $name, its '(Guarded)' shortcuts, any old sign-in entry, installed files and log."
Write-Host "Acrobat itself was not changed."
