namespace VozCrawler.Models;

public class VozPost
{
    public string PostId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserProfileUrl { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string PostTime { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new();
}

public class VozThreadResponse
{
    public string ThreadUrl { get; set; } = string.Empty;
    public string ThreadTitle { get; set; } = string.Empty;
    public int CurrentPage { get; set; }
    public List<VozPost> Posts { get; set; } = new();
}

public class CrawlRequest
{
    public string ThreadEndpoint { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
}

public class CrawlImageRequest
{
    public string Url { get; set; } = string.Empty;
}

public class DownloadImagesRequest
{
    public List<string> ImageUrls { get; set; } = new();
}
