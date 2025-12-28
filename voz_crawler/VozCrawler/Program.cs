using VozCrawler.Services;
using VozCrawler.Models;

namespace VozCrawler
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var mvcBuilder = builder.Services.AddControllersWithViews();
            
            if (builder.Environment.IsDevelopment())
            {
                mvcBuilder.AddRazorRuntimeCompilation();
            }
            
            builder.Services.AddAuthorization();
            builder.Services.AddScoped<IVozCrawlerService, VozCrawlerService>();
            builder.Services.AddHttpClient(); // For image proxy
            builder.Services.AddLogging();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            // MVC routing
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // API endpoints (keeping for backward compatibility)
            app.MapGet("/api/voz/crawl", async (
                string threadEndpoint,
                int page,
                IVozCrawlerService crawlerService) =>
            {
                try
                {
                    var result = await crawlerService.CrawlThreadAsync(threadEndpoint, page);
                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Error crawling thread");
                }
            })
            .WithName("CrawlVozThread")
            .WithOpenApi()
            .WithDescription("Crawl images and posts from a Voz forum thread");

            app.MapPost("/api/voz/crawl", async (
                CrawlRequest request,
                IVozCrawlerService crawlerService) =>
            {
                try
                {
                    var result = await crawlerService.CrawlThreadAsync(request.ThreadEndpoint, request.Page);
                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Error crawling thread");
                }
            })
            .WithName("CrawlVozThreadPost")
            .WithOpenApi()
            .WithDescription("Crawl images and posts from a Voz forum thread using POST request");

            app.MapGet("/api/voz/images", async (
                string threadEndpoint,
                int page,
                IVozCrawlerService crawlerService) =>
            {
                try
                {
                    var result = await crawlerService.CrawlThreadAsync(threadEndpoint, page);
                    var images = result.Posts
                        .SelectMany(p => p.ImageUrls)
                        .Distinct()
                        .ToList();
                    
                    return Results.Ok(new
                    {
                        ThreadUrl = result.ThreadUrl,
                        ThreadTitle = result.ThreadTitle,
                        CurrentPage = result.CurrentPage,
                        TotalImages = images.Count,
                        Images = images
                    });
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Error crawling images");
                }
            })
            .WithName("GetVozImages")
            .WithOpenApi()
            .WithDescription("Get only images from a Voz forum thread page");

            app.Run();
        }
    }
}
