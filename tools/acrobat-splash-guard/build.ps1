# Rebuild AcrobatSplashGuard.exe with the .NET Framework 4.x C# compiler (no SDK needed).
$ErrorActionPreference = 'Stop'
$name = 'AcrobatSplashGuard'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $csc)) {
    throw 'csc.exe from .NET Framework 4.x was not found.'
}
$source = Join-Path $PSScriptRoot "$name.cs"
$output = Join-Path $PSScriptRoot "$name.exe"
& $csc /nologo /target:winexe /optimize+ /platform:anycpu "/out:$output" $source
if ($LASTEXITCODE -ne 0) {
    throw "csc.exe failed with exit code $LASTEXITCODE"
}
$hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $output).Hash
Write-Host "Built $output"
Write-Host "SHA-256 $hash"
