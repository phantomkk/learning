using VozCrawler.Models;

namespace VozCrawler.Services;

public interface IVozCrawlerService
{
    Task<VozThreadResponse> CrawlThreadAsync(string threadEndpoint, int page);
}
