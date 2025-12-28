# Troubleshooting - View Not Found Error

## Issue
The error "The view 'Index' was not found" occurs because the Views folder wasn't properly recognized by the MVC framework.

## What Was Fixed

1. **Updated VozCrawler.csproj**:
   - Removed `<Folder>` entries that treated Views as empty placeholders
   - Added `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` package for better development experience

2. **Updated Program.cs**:
   - Added Razor runtime compilation support for development
   - Removed duplicate `UseAuthorization()` call
   - Added developer exception page for better error messages

## How to Fix

### Option 1: Stop and Restart the Application

1. **Stop the currently running application** (press Ctrl+C in the terminal or stop debugging in Visual Studio)

2. **Clean and rebuild**:
   ```powershell
   dotnet clean
   dotnet build
   ```

3. **Run the application again**:
   ```powershell
   dotnet run
   ```

### Option 2: Use Hot Reload (if supported)

If you're using Visual Studio 2022 or later:
1. Save all files
2. Click the "Hot Reload" button (??) or press `Alt+F10`
3. Wait for the changes to apply

### Option 3: Restart Debugging in Visual Studio

1. Stop debugging (Shift+F5)
2. Clean solution (Build ? Clean Solution)
3. Rebuild solution (Build ? Rebuild Solution)
4. Start debugging again (F5)

## Verify the Fix

After restarting, navigate to:
- `https://localhost:5001` or `http://localhost:5000`

You should see the home page with:
- A welcome message
- Voz Crawler module cards
- Working navigation to Crawl Images and Crawl Posts pages

## File Structure Verification

Ensure your Views folder structure looks like this:

```
Views/
??? _ViewImports.cshtml
??? _ViewStart.cshtml
??? Home/
?   ??? Index.cshtml
??? VozCrawler/
?   ??? CrawlImages.cshtml
?   ??? CrawlPosts.cshtml
?   ??? Index.cshtml
??? Shared/
    ??? _Layout.cshtml
```

## Common Issues

### If you still see the error:

1. **Check case sensitivity**: Ensure file names match exactly (Index.cshtml, not index.cshtml)

2. **Verify file locations**: All view files should be under `voz_crawler/VozCrawler/Views/`

3. **Check _ViewStart.cshtml**: Make sure it's in the Views root folder and contains:
   ```cshtml
   @{
       Layout = null;
   }
   ```

4. **Clear bin and obj folders**:
   ```powershell
   Remove-Item -Path "bin","obj" -Recurse -Force
   dotnet build
   ```

5. **Restart your IDE**: Sometimes Visual Studio needs a restart to pick up new files

## Next Steps

Once the application runs successfully:
1. Test the home page
2. Navigate to Voz Crawler ? Crawl Images
3. Enter a Voz URL and test the crawling functionality
4. Test the download feature

If you continue to experience issues, check the detailed error message in the browser or application logs.
