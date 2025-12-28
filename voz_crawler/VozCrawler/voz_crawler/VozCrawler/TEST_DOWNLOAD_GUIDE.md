# ?? Test Single Image Download

## ?? Purpose

A dedicated test page to download and diagnose a single image URL, specifically for debugging issues with Voz attachment URLs like:
```
https://voz.vn/attachments/1766742048697-webp.3401688/
```

## ?? How to Use

### Step 1: Restart the Application

```powershell
# Stop the app if running (Ctrl+C)
cd D:\Code\learning\voz_crawler\VozCrawler
dotnet run
```

### Step 2: Open the Test Page

Open your browser and navigate to:
```
http://localhost:5134/VozCrawler/TestDownload
```

Or click **"Test Download"** in the sidebar menu.

### Step 3: Test the URL

1. The default URL is already filled in: `https://voz.vn/attachments/1766742048697-webp.3401688/`
2. Click **"Test Download"** button
3. View the results

## ?? What You'll See

### ? Success Response

If the download works, you'll see:
```
Download Successful!
Status Code: 200
Content Type: image/webp
Size: 234.5 KB
Message: Image downloaded successfully
```

Plus response headers showing what the server returned.

### ? Failure Response

If the download fails, you'll see:
```
Download Failed
Status Code: 403 Forbidden
Error: HTTP request failed
Response Content: [error details]
```

## ?? What to Look For

### Status Codes:

| Code | Meaning | Action |
|------|---------|--------|
| **200** | Success | ? Image downloaded |
| **403** | Forbidden | ?? Needs authentication/cookies |
| **404** | Not Found | ? Image deleted |
| **429** | Too Many Requests | ?? Rate limited |
| **500** | Server Error | ?? Retry later |

### Common Issues:

**1. 403 Forbidden**
- **Cause:** Voz.vn requires cookies/authentication
- **Solution:** Try copying cookies from browser (advanced)

**2. 404 Not Found**
- **Cause:** Image deleted from Voz.vn
- **Solution:** Nothing can be done, image is gone

**3. Timeout**
- **Cause:** Network slow or server not responding
- **Solution:** Try again or increase timeout

**4. 0 bytes downloaded**
- **Cause:** Server returned empty response
- **Solution:** URL may be wrong or image removed

## ?? Test Other URLs

You can test any image URL:

1. **Direct image URLs:**
   ```
   https://data.voz.vn/attachments/2024/12/1234567.jpg
   ```

2. **Attachment URLs:**
   ```
   https://voz.vn/attachments/filename.3401688/
   ```

3. **External URLs:**
   ```
   https://example.com/image.jpg
   ```

## ?? Check Server Console

While testing, watch your terminal/console for detailed logs:

```
info: Testing download of URL: https://voz.vn/attachments/...
info: Sending request with headers...
info: Response: 200 - OK
info: Content-Type: image/webp
info: Content-Length: 234567
info: Downloaded 234567 bytes
```

Or for failures:
```
warn: Failed: 403 - Forbidden
warn: Response content: Access denied
```

## ?? What This Test Does

1. **Creates HttpClient** with IHttpClientFactory
2. **Adds all browser headers**:
   - User-Agent (Chrome 120)
   - Referer (Voz.vn)
   - Accept headers
   - Security headers (Sec-Fetch-*)
3. **Sends GET request** to the URL
4. **Logs response details**:
   - Status code
   - Content type
   - Content length
   - All response headers
5. **Returns JSON result** to display

## ?? Debugging Tips

### If Download Fails:

1. **Check the URL in browser**
   - Does it load manually?
   - Do you need to be logged in?

2. **Check response headers**
   - Look for clues in the server response
   - Check if cookies are required

3. **Try different URLs**
   - Test a direct image URL first
   - Then try attachment URL
   - Compare the results

4. **Check server logs**
   - Look for detailed error messages
   - Check for exceptions

### Compare Working vs Not Working:

Test both URLs and compare:
- ? `https://data.voz.vn/attachments/2024/12/image.jpg` (usually works)
- ? `https://voz.vn/attachments/1766742048697-webp.3401688/` (might need auth)

## ?? Next Steps

Once you understand what's failing:

### If 403 Forbidden - Add Cookies:

1. Login to Voz.vn in your browser
2. Open DevTools (F12) ? Application ? Cookies
3. Copy cookie values
4. Add to the download request:

```csharp
httpClient.DefaultRequestHeaders.Add("Cookie", "xf_user=YOUR_ID; xf_session=YOUR_SESSION");
```

### If 404 Not Found:
- Image is deleted, nothing to do
- Try a different page/thread

### If Everything Works:
- The issue might be elsewhere
- Check the bulk download logic
- Test with multiple images

## ?? Files Created

- **Controller:** `VozCrawlerController.TestDownloadSingleImage()` endpoint
- **View:** `Views/VozCrawler/TestDownload.cshtml`
- **Menu:** Added to sidebar in `_Layout.cshtml`

## ? Quick Reference

```
URL: http://localhost:5134/VozCrawler/TestDownload
Default Test URL: https://voz.vn/attachments/1766742048697-webp.3401688/
Endpoint: GET /VozCrawler/TestDownloadSingleImage?url={url}
```

## ?? Ready to Test!

1. Restart your app
2. Go to http://localhost:5134/VozCrawler/TestDownload
3. Click "Test Download"
4. See what happens!

---

**Tip:** Keep the server console visible to see detailed logs while testing!
