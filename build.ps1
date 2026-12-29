param([switch]$Samples,[switch]$TestUI)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
    $compiler = Join-Path $fx 'csc.exe'
    $out = Join-Path $PSScriptRoot 'build'
    New-Item -ItemType Directory -Force -Path $out | Out-Null
    $flags = @('/nologo','/codepage:65001','/target:winexe','/optimize+','/platform:anycpu',
        "/lib:$fx\WPF",'/r:WindowsBase.dll','/r:PresentationCore.dll',
        '/r:PresentationFramework.dll','/r:System.Xaml.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll')
    if(Test-Path assets\support.png) { $flags += '/resource:assets\support.png,FishSlip.support' }
    & $compiler @flags '/define:TEST' '/out:build\Tests.exe' 'src\*.cs'
    if($LASTEXITCODE -ne 0) {throw 'Build failed'}
    function Invoke-FishSlipBuildTool([string]$option) {
        $test=Start-Process -FilePath "$out\Tests.exe" -ArgumentList $option -WorkingDirectory $out -WindowStyle Hidden -PassThru -Wait
        if($test.ExitCode -ne 0) {throw "Failed $option ($($test.ExitCode))"}
    }
    Invoke-FishSlipBuildTool '--check'
    if($Samples) {
        Invoke-FishSlipBuildTool '--art'
        Copy-Item build\fish.ico assets\fish.ico
        Copy-Item build\banner.png docs\banner.png
    }
    if($TestUI) { Invoke-FishSlipBuildTool '--ui-test' }
    & $compiler @flags '/win32icon:assets\fish.ico' '/out:build\FishSlip.exe' 'src\*.cs'
    if($LASTEXITCODE -ne 0) {throw 'Build failed'}
    Write-Host 'Checks passed. Built build\FishSlip.exe'
} finally { Pop-Location }
