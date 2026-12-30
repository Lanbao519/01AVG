$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = 'Builds\Preview'
    New-Item -ItemType Directory -Path $out -Force | Out-Null
    Copy-Item 'Assets\AVG\Resources\Rain' $out -Recurse -Force -Exclude *.meta
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe "/out:$out\RainStation.exe" Assets\AVG\RainStation.cs
    if ($LASTEXITCODE) { throw 'Compilation failed' }
} finally { Pop-Location }
