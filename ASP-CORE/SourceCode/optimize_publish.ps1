$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

Write-Host "1. Cleaning old publish folders..."
if (Test-Path "publish_optimized") { Remove-Item -Recurse -Force "publish_optimized" }
if (Test-Path "publish_clean") { Remove-Item -Recurse -Force "publish_clean" }
if (Test-Path "publish_for_somee.zip") { Remove-Item -Force "publish_for_somee.zip" }

Write-Host "2. Running dotnet publish..."
dotnet publish -c Release -o publish_optimized --no-restore

Write-Host "3. Trimming unnecessary platform runtimes and debug files..."
if (Test-Path "publish_optimized\runtimes") {
    $nonWindows = Get-ChildItem "publish_optimized\runtimes" | Where-Object { $_.Name -notin @("win", "win-x64", "win-x86") }
    foreach ($item in $nonWindows) {
        Write-Host "   Removing runtime: $($item.Name)"
        Remove-Item -Recurse -Force $item.FullName
    }
}

Get-ChildItem -Recurse "publish_optimized" -Include "*.pdb", "*.map" | ForEach-Object {
    Remove-Item -Force $_.FullName
}

$uncompressedBytes = (Get-ChildItem -Recurse "publish_optimized" | Measure-Object -Property Length -Sum).Sum
$uncompressedMB = [math]::Round($uncompressedBytes / 1MB, 2)
Write-Host "4. Optimized publish folder size: $uncompressedMB MB"

Write-Host "5. Creating publish_for_somee.zip..."
Compress-Archive -Path "publish_optimized\*" -DestinationPath "publish_for_somee.zip" -CompressionLevel Optimal

$zipBytes = (Get-Item "publish_for_somee.zip").Length
$zipMB = [math]::Round($zipBytes / 1MB, 2)
Write-Host "SUCCESS! Final Zip file: publish_for_somee.zip ($zipMB MB)"
