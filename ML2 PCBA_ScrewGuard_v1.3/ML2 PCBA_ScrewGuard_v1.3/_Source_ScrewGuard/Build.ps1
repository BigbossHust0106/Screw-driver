param([string]$Vendor = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = "Stop"
Push-Location $PSScriptRoot
try {
    $Vendor = (Resolve-Path $Vendor).Path
    New-Item libs,dist -Force -ItemType Directory | Out-Null
    foreach ($name in 'ScrewBll.dll','ScrewCommon.dll','ScrewModel.dll','ScrewMotion.dll','SSW.ico') {
        Copy-Item (Join-Path $Vendor $name) libs -Force
    }
    dotnet build Launcher/Launcher.csproj -c Release
    if ($LASTEXITCODE) { throw "Launcher build failed" }
    dotnet build Status/Status.csproj -c Release
    if ($LASTEXITCODE) { throw "Status build failed" }
    Copy-Item Status/bin/Release/net45/ScrewGuard_Status.exe dist -Force
    Copy-Item Launcher/bin/Release/net45/ScrewUI_Guard.exe dist -Force
    Copy-Item ScrewGuard/bin/Release/net45/ScrewGuard.dll dist -Force
    Copy-Item Launcher/App.config dist/ScrewUI_Guard.exe.config -Force
    dotnet run --project Tools/BuildUI.csproj -c Release -- (Join-Path $Vendor 'ScrewUI.exe') dist/ScrewGuard.dll dist/ScrewUI.Guarded.bin
    if ($LASTEXITCODE) { throw "UI build failed. Discard dist." }
    Get-FileHash dist/* -Algorithm SHA256
} finally { Pop-Location }
