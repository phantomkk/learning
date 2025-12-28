@echo off
echo ========================================
echo   Voz Crawler - Complete Restart
echo ========================================
echo.

REM Ensure we're in the correct directory
cd /d "%~dp0"

echo Current Directory: %CD%
echo.

REM Verify we're in the right place
if not exist "VozCrawler.csproj" (
    echo ERROR: VozCrawler.csproj not found in current directory!
    echo Please ensure you're running this script from the VozCrawler project directory.
    echo Expected location: D:\Code\learning\voz_crawler\VozCrawler\
    pause
    exit /b 1
)

if not exist "Views" (
    echo ERROR: Views folder not found!
    echo Please ensure all project files are present.
    pause
    exit /b 1
)

echo [OK] Project structure verified
echo.

echo Step 1: Stopping any running instances...
taskkill /F /IM VozCrawler.exe 2>nul
taskkill /F /IM dotnet.exe 2>nul
timeout /t 2 /nobreak >nul
echo [OK] Done.
echo.

echo Step 2: Cleaning build artifacts...
if exist "bin" rmdir /s /q "bin"
if exist "obj" rmdir /s /q "obj"
echo [OK] Clean completed.
echo.

echo Step 3: Restoring packages...
dotnet restore
if errorlevel 1 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)
echo [OK] Restore completed.
echo.

echo Step 4: Building project...
dotnet build
if errorlevel 1 (
    echo ERROR: Build failed
    pause
    exit /b 1
)
echo [OK] Build completed successfully.
echo.

echo Step 5: Starting application...
echo.
echo ========================================
echo   Application Starting...
echo ========================================
echo.
echo Once started, open your browser to:
echo   - https://localhost:7160
echo   - http://localhost:5134
echo.
echo Press Ctrl+C to stop the application
echo.

dotnet run

pause
