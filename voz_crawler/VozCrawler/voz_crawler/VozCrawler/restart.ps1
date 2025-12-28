# Voz Crawler - Complete Restart Script
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Voz Crawler - Complete Restart" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Ensure we're in the correct directory
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

Write-Host "Current Directory: $(Get-Location)" -ForegroundColor Cyan
Write-Host ""

# Verify we're in the right place
if (-not (Test-Path "VozCrawler.csproj")) {
    Write-Host "ERROR: VozCrawler.csproj not found in current directory!" -ForegroundColor Red
    Write-Host "Please ensure you're running this script from the VozCrawler project directory." -ForegroundColor Red
    Write-Host "Expected location: D:\Code\learning\voz_crawler\VozCrawler\" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

if (-not (Test-Path "Views")) {
    Write-Host "ERROR: Views folder not found!" -ForegroundColor Red
    Write-Host "Please ensure all project files are present." -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "? Project structure verified" -ForegroundColor Green
Write-Host ""

# Step 1: Kill running processes
Write-Host "Step 1: Stopping any running instances..." -ForegroundColor Yellow
Get-Process | Where-Object { $_.ProcessName -like "*VozCrawler*" -or ($_.ProcessName -eq "dotnet" -and $_.MainWindowTitle -like "*VozCrawler*") } | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host "? Done." -ForegroundColor Green
Write-Host ""

# Step 2: Clean build artifacts
Write-Host "Step 2: Cleaning build artifacts..." -ForegroundColor Yellow
if (Test-Path "bin") { Remove-Item -Path "bin" -Recurse -Force }
if (Test-Path "obj") { Remove-Item -Path "obj" -Recurse -Force }
Write-Host "? Clean completed." -ForegroundColor Green
Write-Host ""

# Step 3: Restore packages
Write-Host "Step 3: Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to restore packages" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
Write-Host "? Restore completed." -ForegroundColor Green
Write-Host ""

# Step 4: Build project
Write-Host "Step 4: Building project..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Build failed" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
Write-Host "? Build completed successfully." -ForegroundColor Green
Write-Host ""

# Step 5: Start application
Write-Host "Step 5: Starting application..." -ForegroundColor Yellow
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Application Starting..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Once started, open your browser to:" -ForegroundColor Yellow
Write-Host "  • https://localhost:7160" -ForegroundColor White
Write-Host "  • http://localhost:5134" -ForegroundColor White
Write-Host ""
Write-Host "Press Ctrl+C to stop the application" -ForegroundColor Gray
Write-Host ""

dotnet run
