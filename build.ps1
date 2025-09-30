# Build script for MediaBar plugin

# Ensure we're in the right directory
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Clean any previous build artifacts
if (Test-Path "bin") {
    Remove-Item -Recurse -Force "bin"
}
if (Test-Path "obj") {
    Remove-Item -Recurse -Force "obj"
}

# Restore dependencies
Write-Host "Restoring dependencies..." -ForegroundColor Cyan
dotnet restore

# Build the project
Write-Host "Building project..." -ForegroundColor Cyan
dotnet build -c Release

# Check if build was successful
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed with exit code $LASTEXITCODE" -ForegroundColor Red
    exit $LASTEXITCODE
}

# Copy the output DLL to a convenient location
Write-Host "Copying output files..." -ForegroundColor Cyan
$outputDir = "output"
if (-not (Test-Path $outputDir)) {
    New-Item -ItemType Directory -Path $outputDir | Out-Null
}

Copy-Item "bin\Release\netstandard2.0\MediaBrowser.Plugins.MediaBar.dll" -Destination $outputDir

Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host "Plugin DLL is available at: $outputDir\MediaBrowser.Plugins.MediaBar.dll" -ForegroundColor Yellow