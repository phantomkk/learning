# ?? IMMEDIATE ACTION REQUIRED

## The Problem
You're getting "The view 'Index' was not found" because you're **running the application from the WRONG DIRECTORY**.

## The Solution (Choose ONE method)

---

### ?? METHOD 1: Use the Automated Script (RECOMMENDED)

1. **Open PowerShell** (Right-click Start ? Windows PowerShell)

2. **Navigate to the project directory:**
   ```powershell
   cd D:\Code\learning\voz_crawler\VozCrawler
   ```

3. **Run the restart script:**
   ```powershell
   .\restart.ps1
   ```

   If you get a security error, run this first:
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   .\restart.ps1
   ```

4. **Wait for the application to start**, then open your browser to:
   - **http://localhost:5134** or
   - **https://localhost:7160**

---

### ?? METHOD 2: Manual Steps

1. **Open PowerShell or Command Prompt**

2. **Navigate to the CORRECT directory:**
   ```powershell
   cd D:\Code\learning\voz_crawler\VozCrawler
   ```

3. **Verify you're in the right place:**
   ```powershell
   dir
   ```
   
   You should see: `Program.cs`, `VozCrawler.csproj`, `Views`, `Controllers`, etc.

4. **Clean everything:**
   ```powershell
   dotnet clean
   Remove-Item bin,obj -Recurse -Force -ErrorAction SilentlyContinue
   ```

5. **Restore, build, and run:**
   ```powershell
   dotnet restore
   dotnet build
   dotnet run
   ```

6. **Open browser to:** http://localhost:5134

---

### ?? METHOD 3: Visual Studio

1. **Close Visual Studio completely**

2. **Delete these folders:**
   - `D:\Code\learning\voz_crawler\VozCrawler\bin`
   - `D:\Code\learning\voz_crawler\VozCrawler\obj`

3. **Open Visual Studio**

4. **Open the project file:**
   File ? Open ? Project/Solution ? Navigate to:
   `D:\Code\learning\voz_crawler\VozCrawler\VozCrawler.csproj`

5. **In Solution Explorer:**
   - Right-click on `VozCrawler` project ? Clean
   - Right-click on `VozCrawler` project ? Rebuild

6. **Press F5** to run

7. **Browser should automatically open**

---

## ? How to Know It's Working

You'll see this in the console:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7160
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5134
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

And the browser will show:
- ? Home page titled "Welcome to Web Crawler"
- ? A spider icon
- ? Voz Crawler module card
- ? Clickable buttons for "Crawl Images" and "Crawl Posts"

---

## ? Common Mistakes

### Mistake #1: Running from wrong directory
**WRONG:**
```powershell
cd D:\Code\learning
dotnet run  # ? This won't work!
```

**RIGHT:**
```powershell
cd D:\Code\learning\voz_crawler\VozCrawler
dotnet run  # ? This will work!
```

### Mistake #2: Not cleaning build artifacts
Always clean before rebuilding:
```powershell
dotnet clean
```

### Mistake #3: Port already in use
If you see "address already in use" error:
```powershell
# Find and kill the process
netstat -ano | findstr :5134
taskkill /PID <PID> /F
```

---

## ?? Still Not Working?

Run this diagnostic:

```powershell
# Navigate to project
cd D:\Code\learning\voz_crawler\VozCrawler

# Check current location
Write-Host "Current directory: $(Get-Location)"

# Verify files exist
Write-Host "VozCrawler.csproj exists: $(Test-Path VozCrawler.csproj)"
Write-Host "Views folder exists: $(Test-Path Views)"
Write-Host "Views\Home\Index.cshtml exists: $(Test-Path Views\Home\Index.cshtml)"
```

All should return `True`. If any return `False`, your files are in the wrong location.

---

## ?? Next Steps After Success

Once the app is running:

1. **Test Home Page:** http://localhost:5134
2. **Click "Crawl Images"**
3. **Enter this test URL:**
   ```
   https://voz.vn/t/no-sex-vitamin-gai-xinh-moi-ngay-cho-%C4%91oi-mat-sang-khoe-%C4%91ep.783806/page-547
   ```
4. **Click "Crawl Images" button**
5. **Wait for results** (may take 30-60 seconds on first run)
6. **View images** in the grid
7. **Click "Download All Images"** to test ZIP download

---

**Remember:** Always run from `D:\Code\learning\voz_crawler\VozCrawler\` directory!
