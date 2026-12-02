$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$publishDir = Join-Path $projectRoot 'release\win-x64'
$zipPath = Join-Path $projectRoot 'release\MHGU-Forge-6.2-RC25-win-x64.zip'

$sdks = & dotnet --list-sdks
if (-not ($sdks | Where-Object { $_ -match '^10\.' })) {
    throw '.NET 10 SDK is required to create the Windows release package.'
}

if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publishDir | Out-Null
Push-Location $projectRoot
try {
    dotnet restore
    if ($LASTEXITCODE -ne 0) { throw 'dotnet restore failed.' }
    dotnet publish -c Release -p:PublishProfile=Portable-win-x64 -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }
} finally { Pop-Location }

Copy-Item (Join-Path $projectRoot 'README.md') $publishDir
Copy-Item (Join-Path $projectRoot 'ASSET-NOTICES.md') $publishDir
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
New-Item -ItemType Directory -Force -Path (Split-Path $zipPath) | Out-Null
Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $zipPath -CompressionLevel Optimal
Write-Host "Portable release package created: $zipPath" -ForegroundColor Green
Write-Host 'No Data directory is bundled. Existing user data stays local and portable.'
