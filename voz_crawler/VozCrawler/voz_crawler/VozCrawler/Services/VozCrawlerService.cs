using Microsoft.Playwright;
using VozCrawler.Models;

namespace VozCrawler.Services;

public class VozCrawlerService : IVozCrawlerService
{
    private const string BaseUrl = "https://voz.vn";
    private readonly ILogger<VozCrawlerService> _logger;

    public VozCrawlerService(ILogger<VozCrawlerService> logger)
    {
        _logger = logger;
    }

    public async Task<VozThreadResponse> CrawlThreadAsync(string threadEndpoint, int page)
    {
        var url = $"{BaseUrl}/t/{threadEndpoint}/page-{page}";
        _logger.LogInformation("Crawling URL: {Url}", url);

        var response = new VozThreadResponse
        {
            ThreadUrl = url,
            CurrentPage = page,
            Posts = new List<VozPost>()
        };

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
        });

        var browserPage = await context.NewPageAsync();

        try
        {
            await browserPage.GotoAsync(url, new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded,
                Timeout = 60000
            });

            // Get thread title
            var titleElement = await browserPage.QuerySelectorAsync("h1.p-title-value");
            if (titleElement != null)
            {
                response.ThreadTitle = await titleElement.InnerTextAsync();
            }

            // Get all posts - find article elements with class message--post
            var postElements = await browserPage.QuerySelectorAllAsync("article.message--post");

            foreach (var postElement in postElements)
            {
                try
                {
                    var post = await ExtractPostDataAsync(postElement);
                    if (post != null)
                    {
                        response.Posts.Add(post);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error extracting post data");
                }
            }

            _logger.LogInformation("Crawled {PostCount} posts from page {Page}", response.Posts.Count, page);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crawling URL: {Url}", url);
            throw;
        }
        finally
        {
            await browserPage.CloseAsync();
        }

        return response;
    }

    private async Task<VozPost?> ExtractPostDataAsync(IElementHandle postElement)
    {
        var post = new VozPost();

        // Get post ID from data-content attribute
        var postId = await postElement.GetAttributeAsync("data-content");
        post.PostId = postId ?? string.Empty;

        // User info container: div.message-cell--user
        var userCell = await postElement.QuerySelectorAsync("div.message-cell--user");
        if (userCell != null)
        {
            // Username: a.username
            var usernameElement = await userCell.QuerySelectorAsync("a.username");
            if (usernameElement != null)
            {
                post.UserName = await usernameElement.InnerTextAsync();
                var href = await usernameElement.GetAttributeAsync("href");
                post.UserProfileUrl = href != null ? $"{BaseUrl}{href}" : string.Empty;
            }

            // Avatar: a.avatar img
            var avatarImg = await userCell.QuerySelectorAsync("a.avatar img");
            if (avatarImg != null)
            {
                var src = await avatarImg.GetAttributeAsync("src");
                post.AvatarUrl = src ?? string.Empty;
            }
        }

        // Post container: div.message-cell--main
        var mainCell = await postElement.QuerySelectorAsync("div.message-cell--main");
        if (mainCell != null)
        {
            // Time: time.u-dt
            var timeElement = await mainCell.QuerySelectorAsync("time.u-dt");
            if (timeElement != null)
            {
                var datetime = await timeElement.GetAttributeAsync("datetime");
                post.PostTime = datetime ?? string.Empty;
            }

            // Content: div.bbWrapper
            var contentWrapper = await mainCell.QuerySelectorAsync("div.bbWrapper");
            if (contentWrapper != null)
            {
                post.Content = await contentWrapper.InnerTextAsync();

                // Extract images from bbWrapper
                // Images can have class bbImage and use data-src for lazy loading
                var images = await contentWrapper.QuerySelectorAllAsync("img.bbImage");
                foreach (var img in images)
                {
                    // Try data-src first (for lazy-loaded images), then src
                    var dataSrc = await img.GetAttributeAsync("data-src");
                    var src = await img.GetAttributeAsync("src");

                    var imageUrl = dataSrc ?? src;
                    if (!string.IsNullOrEmpty(imageUrl) && !imageUrl.StartsWith("data:"))
                    {
                        // Make absolute URL if relative
                        if (imageUrl.StartsWith("/"))
                        {
                            imageUrl = $"{BaseUrl}{imageUrl}";
                        }
                        post.ImageUrls.Add(imageUrl);
                    }
                }

                // Also check for images in bbImageWrapper (they have data-src on the wrapper)
                var imageWrappers = await contentWrapper.QuerySelectorAllAsync("div.bbImageWrapper");
                foreach (var wrapper in imageWrappers)
                {
                    var dataSrc = await wrapper.GetAttributeAsync("data-src");
                    if (!string.IsNullOrEmpty(dataSrc) && !post.ImageUrls.Contains(dataSrc))
                    {
                        if (dataSrc.StartsWith("/"))
                        {
                            dataSrc = $"{BaseUrl}{dataSrc}";
                        }
                        post.ImageUrls.Add(dataSrc);
                    }
                }
            }
        }

        return post;
    }
}
