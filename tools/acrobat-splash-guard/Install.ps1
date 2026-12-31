# Manual per-user install (normally NOT needed: Patchbay's framework installs and starts this
# helper automatically after a successful apply of the acrobat-20270101 module).
# Copies the silent resident guard to %LOCALAPPDATA%\Programs\AcrobatSplashGuard, registers it
# under HKCU Run with --resident, starts it hidden, and removes leftovers from the earlier
# "(Guarded) shortcut" edition. No administrator rights; no Acrobat binary is modified.
$ErrorActionPreference = 'Stop'
$name = 'AcrobatSplashGuard'
$source = Join-Path $PSScriptRoot "$name.exe"
if (-not (Test-Path -LiteralPath $source)) {
    throw "Missing $name.exe next to Install.ps1"
}

$installDir = Join-Path $env:LOCALAPPDATA "Programs\$name"
$target = Join-Path $installDir "$name.exe"
New-Item -ItemType Directory -Force -Path $installDir | Out-Null

Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 300
Copy-Item -LiteralPath $source -Destination $target -Force

# Remove launchers created by the earlier on-demand prototype, if any.
$shortcutName = 'Adobe Acrobat (Guarded).lnk'
foreach ($dir in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
    $old = Join-Path $dir $shortcutName
    if (Test-Path -LiteralPath $old) { Remove-Item -LiteralPath $old -Force }
}

$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
if (-not (Test-Path -LiteralPath $runKey)) { New-Item -Path $runKey -Force | Out-Null }
Set-ItemProperty -LiteralPath $runKey -Name $name -Value ('"' + $target + '" --resident')
Start-Process -FilePath $target -ArgumentList '--resident' -WindowStyle Hidden

Write-Host "Installed and started $name (silent, event-driven resident guard)."
Write-Host "  program : $target"
Write-Host "  startup : HKCU\Software\Microsoft\Windows\CurrentVersion\Run\$name"
Write-Host "  log     : $env:LOCALAPPDATA\AcrobatSplashGuard\guard.log"
Write-Host "Normally Patchbay installs this automatically when the Acrobat module is applied."
