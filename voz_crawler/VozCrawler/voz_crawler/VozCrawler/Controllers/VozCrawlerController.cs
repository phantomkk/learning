using Microsoft.AspNetCore.Mvc;
using VozCrawler.Models;
using VozCrawler.Services;
using System.Text.RegularExpressions;
using System.IO.Compression;

namespace VozCrawler.Controllers;

public class VozCrawlerController : Controller
{
    private readonly IVozCrawlerService _crawlerService;
    private readonly ILogger<VozCrawlerController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public VozCrawlerController(
        IVozCrawlerService crawlerService, 
        ILogger<VozCrawlerController> logger,
        IHttpClientFactory httpClientFactory)
    {
        _crawlerService = crawlerService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult CrawlImages()
    {
        return View();
    }

    public IActionResult CrawlPosts()
    {
        return View();
    }

    public IActionResult TestDownload()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ProxyImage([FromQuery] string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return BadRequest("URL is required");
        }

        try
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            httpClient.DefaultRequestHeaders.Add("Referer", "https://voz.vn/");
            
            var response = await httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var imageBytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
            
            return File(imageBytes, contentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error proxying image: {Url}", url);
            return StatusCode(500, "Failed to fetch image");
        }
    }

    [HttpPost]
    [ActionName("CrawlImages")]
    public async Task<IActionResult> CrawlImagesAsync([FromBody] CrawlImageRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Url))
            {
                return BadRequest(new { error = "URL is required" });
            }

            // Parse the URL to extract thread endpoint and page number
            var (threadEndpoint, page) = ParseVozUrl(request.Url);

            if (string.IsNullOrEmpty(threadEndpoint))
            {
                return BadRequest(new { error = "Invalid Voz URL format" });
            }

            _logger.LogInformation("Starting crawl for thread: {ThreadEndpoint}, page: {Page}", threadEndpoint, page);

            var result = await _crawlerService.CrawlThreadAsync(threadEndpoint, page);
            
            var images = result.Posts
                .SelectMany(p => p.ImageUrls)
                .Distinct()
                .ToList();

            _logger.LogInformation("Crawl completed. Found {ImageCount} images", images.Count);

            return Ok(new
            {
                threadUrl = result.ThreadUrl,
                threadTitle = result.ThreadTitle,
                currentPage = result.CurrentPage,
                totalImages = images.Count,
                images = images
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crawling images from URL: {Url}", request.Url);
            return StatusCode(500, new { 
                error = "Failed to crawl images", 
                message = ex.Message,
                details = ex.InnerException?.Message ?? string.Empty
            });
        }
    }

    [HttpPost]
    [ActionName("CrawlPosts")]
    public async Task<IActionResult> CrawlPostsAsync([FromBody] CrawlImageRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Url))
            {
                return BadRequest(new { error = "URL is required" });
            }

            var (threadEndpoint, page) = ParseVozUrl(request.Url);

            if (string.IsNullOrEmpty(threadEndpoint))
            {
                return BadRequest(new { error = "Invalid Voz URL format" });
            }

            _logger.LogInformation("Starting crawl for posts: {ThreadEndpoint}, page: {Page}", threadEndpoint, page);

            var result = await _crawlerService.CrawlThreadAsync(threadEndpoint, page);

            _logger.LogInformation("Crawl completed. Found {PostCount} posts", result.Posts.Count);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crawling posts from URL: {Url}", request.Url);
            return StatusCode(500, new { 
                error = "Failed to crawl posts", 
                message = ex.Message,
                details = ex.InnerException?.Message ?? string.Empty
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> TestDownloadSingleImage([FromQuery] string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            url = "https://voz.vn/attachments/1766742048697-webp.3401688/";
        }

        try
        {
            _logger.LogInformation("Testing download of URL: {Url}", url);

            // Create handler with redirect and decompression support
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 5,
                AutomaticDecompression = System.Net.DecompressionMethods.All,
                UseCookies = true
            };

            using var httpClient = new HttpClient(handler);
            
            // Add all browser headers
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            httpClient.DefaultRequestHeaders.Add("Accept", "image/avif,image/webp,image/apng,image/svg+xml,image/*,*/*;q=0.8");
            httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9,vi;q=0.8");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Not_A Brand\";v=\"8\", \"Chromium\";v=\"120\", \"Google Chrome\";v=\"120\"");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "image");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "no-cors");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
            httpClient.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
            httpClient.DefaultRequestHeaders.Add("Pragma", "no-cache");
            
            // Add Referer after other headers
            httpClient.DefaultRequestHeaders.Referrer = new Uri("https://voz.vn/");
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            _logger.LogInformation("Sending request with headers and redirect support...");
            var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

            _logger.LogInformation("Response: {StatusCode} - {Reason}", response.StatusCode, response.ReasonPhrase);
            _logger.LogInformation("Final URL: {FinalUrl}", response.RequestMessage?.RequestUri?.ToString() ?? "N/A");
            _logger.LogInformation("Content-Type: {ContentType}", response.Content.Headers.ContentType?.MediaType ?? "N/A");
            _logger.LogInformation("Content-Length: {Length}", response.Content.Headers.ContentLength?.ToString() ?? "N/A");

            if (response.IsSuccessStatusCode)
            {
                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                _logger.LogInformation("Downloaded {Size} bytes", imageBytes.Length);

                var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
                
                // Try to detect if it's actually an HTML error page
                var isHtml = contentType.Contains("html", StringComparison.OrdinalIgnoreCase);
                if (isHtml && imageBytes.Length < 10000)
                {
                    var htmlContent = System.Text.Encoding.UTF8.GetString(imageBytes);
                    _logger.LogWarning("Got HTML response instead of image: {Content}", htmlContent.Substring(0, Math.Min(500, htmlContent.Length)));
                    
                    return Ok(new
                    {
                        success = false,
                        statusCode = (int)response.StatusCode,
                        contentType = contentType,
                        size = imageBytes.Length,
                        message = "Received HTML instead of image - likely an error page",
                        htmlSnippet = htmlContent.Substring(0, Math.Min(500, htmlContent.Length)),
                        finalUrl = response.RequestMessage?.RequestUri?.ToString(),
                        headers = response.Headers.Select(h => new { key = h.Key, value = string.Join(", ", h.Value) }).ToList()
                    });
                }
                
                return Ok(new
                {
                    success = true,
                    statusCode = (int)response.StatusCode,
                    contentType = contentType,
                    size = imageBytes.Length,
                    message = "Image downloaded successfully",
                    finalUrl = response.RequestMessage?.RequestUri?.ToString(),
                    headers = response.Headers.Select(h => new { key = h.Key, value = string.Join(", ", h.Value) }).ToList()
                });
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Failed: {StatusCode} - {Content}", response.StatusCode, errorContent.Substring(0, Math.Min(500, errorContent.Length)));

                return Ok(new
                {
                    success = false,
                    statusCode = (int)response.StatusCode,
                    reason = response.ReasonPhrase,
                    content = errorContent.Length > 500 ? errorContent.Substring(0, 500) + "..." : errorContent,
                    contentLength = errorContent.Length,
                    finalUrl = response.RequestMessage?.RequestUri?.ToString(),
                    headers = response.Headers.Select(h => new { key = h.Key, value = string.Join(", ", h.Value) }).ToList()
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing download");
            return Ok(new
            {
                success = false,
                error = ex.Message,
                exceptionType = ex.GetType().Name,
                innerException = ex.InnerException?.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> DownloadImages([FromBody] DownloadImagesRequest request)
    {
        try
        {
            if (request.ImageUrls == null || request.ImageUrls.Count == 0)
            {
                return BadRequest(new { error = "No image URLs provided" });
            }

            _logger.LogInformation("Starting download of {Count} images", request.ImageUrls.Count);

            // Create handler with redirect and decompression support
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 5,
                AutomaticDecompression = System.Net.DecompressionMethods.All,
                UseCookies = true
            };

            using var httpClient = new HttpClient(handler);
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            httpClient.DefaultRequestHeaders.Add("Accept", "image/avif,image/webp,image/apng,image/svg+xml,image/*,*/*;q=0.8");
            httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9,vi;q=0.8");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Not_A Brand\";v=\"8\", \"Chromium\";v=\"120\", \"Google Chrome\";v=\"120\"");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "image");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "no-cors");
            httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
            httpClient.DefaultRequestHeaders.Referrer = new Uri("https://voz.vn/");
            httpClient.Timeout = TimeSpan.FromMinutes(10);

            using var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                var successCount = 0;
                var failedUrls = new List<string>();
                
                for (int i = 0; i < request.ImageUrls.Count; i++)
                {
                    var imageUrl = request.ImageUrls[i];
                    var retryCount = 0;
                    var maxRetries = 3;
                    var downloaded = false;

                    while (retryCount < maxRetries && !downloaded)
                    {
                        try
                        {
                            _logger.LogInformation("Downloading image {Index}/{Total} (attempt {Retry}/{MaxRetry}): {Url}", 
                                i + 1, request.ImageUrls.Count, retryCount + 1, maxRetries, imageUrl);

                            var response = await httpClient.GetAsync(imageUrl);
                            
                            if (response.IsSuccessStatusCode)
                            {
                                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                                
                                // Verify we got actual image data
                                if (imageBytes.Length == 0)
                                {
                                    _logger.LogWarning("Downloaded empty file for image {Index}", i + 1);
                                    retryCount++;
                                    if (retryCount < maxRetries)
                                    {
                                        await Task.Delay(1000 * retryCount);
                                        continue;
                                    }
                                    break;
                                }

                                // Check if we got HTML instead of an image
                                var contentType = response.Content.Headers.ContentType?.MediaType ?? "";
                                if (contentType.Contains("html", StringComparison.OrdinalIgnoreCase))
                                {
                                    _logger.LogWarning("Received HTML instead of image for {Index}: {Url}", i + 1, imageUrl);
                                    retryCount++;
                                    if (retryCount < maxRetries)
                                    {
                                        await Task.Delay(1000 * retryCount);
                                        continue;
                                    }
                                    break;
                                }

                                var imageExtension = GetImageExtension(imageUrl, contentType);
                                var imageFileName = $"image_{(i + 1):D4}{imageExtension}";

                                var zipEntry = archive.CreateEntry(imageFileName, CompressionLevel.Optimal);
                                using var entryStream = zipEntry.Open();
                                await entryStream.WriteAsync(imageBytes);
                                
                                successCount++;
                                downloaded = true;
                                _logger.LogInformation("Successfully downloaded: {FileName} ({Size} bytes)", 
                                    imageFileName, imageBytes.Length);
                            }
                            else
                            {
                                _logger.LogWarning("Failed to download image {Index}: HTTP {StatusCode} - {Reason}", 
                                    i + 1, response.StatusCode, response.ReasonPhrase);
                                
                                retryCount++;
                                if (retryCount < maxRetries)
                                {
                                    await Task.Delay(1000 * retryCount);
                                }
                            }
                        }
                        catch (TaskCanceledException ex)
                        {
                            _logger.LogError(ex, "Timeout downloading image {Index}: {Url}", i + 1, imageUrl);
                            retryCount++;
                            if (retryCount < maxRetries)
                            {
                                await Task.Delay(2000 * retryCount);
                            }
                        }
                        catch (HttpRequestException ex)
                        {
                            _logger.LogError(ex, "HTTP error downloading image {Index}: {Url}", i + 1, imageUrl);
                            retryCount++;
                            if (retryCount < maxRetries)
                            {
                                await Task.Delay(1000 * retryCount);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Unexpected error downloading image {Index}: {Url}", i + 1, imageUrl);
                            break;
                        }
                    }

                    if (!downloaded)
                    {
                        failedUrls.Add(imageUrl);
                    }
                }

                _logger.LogInformation("Download completed. Successfully downloaded {SuccessCount}/{Total} images. Failed: {FailedCount}", 
                    successCount, request.ImageUrls.Count, failedUrls.Count);
                
                if (failedUrls.Count > 0)
                {
                    _logger.LogWarning("Failed URLs: {FailedUrls}", string.Join(", ", failedUrls));
                }
            }

            memoryStream.Position = 0;
            var zipFileName = $"voz_images_{DateTime.Now:yyyyMMddHHmmss}.zip";
            
            return File(memoryStream.ToArray(), "application/zip", zipFileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ZIP file");
            return StatusCode(500, new { 
                error = "Failed to download images", 
                message = ex.Message 
            });
        }
    }

    private (string threadEndpoint, int page) ParseVozUrl(string url)
    {
        try
        {
            // Pattern: https://voz.vn/t/{thread-endpoint}/page-{page}
            // or https://voz.vn/t/{thread-endpoint}/ (defaults to page 1)
            
            var match = Regex.Match(url, @"voz\.vn/t/([^/]+)(?:/page-(\d+))?", RegexOptions.IgnoreCase);
            
            if (match.Success)
            {
                var threadEndpoint = match.Groups[1].Value;
                var pageStr = match.Groups[2].Value;
                var page = string.IsNullOrEmpty(pageStr) ? 1 : int.Parse(pageStr);
                
                return (threadEndpoint, page);
            }

            return (string.Empty, 1);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing URL: {Url}", url);
            return (string.Empty, 1);
        }
    }

    private string GetImageExtension(string imageUrl, string? contentType = null)
    {
        try
        {
            // Try to get extension from content type first
            if (!string.IsNullOrEmpty(contentType))
            {
                var extFromContentType = contentType.ToLower() switch
                {
                    "image/jpeg" => ".jpg",
                    "image/jpg" => ".jpg",
                    "image/png" => ".png",
                    "image/gif" => ".gif",
                    "image/webp" => ".webp",
                    "image/bmp" => ".bmp",
                    _ => null
                };

                if (extFromContentType != null)
                    return extFromContentType;
            }

            // Fallback to URL extension
            var uri = new Uri(imageUrl);
            var extFromUrl = Path.GetExtension(uri.AbsolutePath);
            
            if (string.IsNullOrEmpty(extFromUrl))
            {
                extFromUrl = ".jpg";
            }

            return extFromUrl;
        }
        catch
        {
            return ".jpg";
        }
    }
}
