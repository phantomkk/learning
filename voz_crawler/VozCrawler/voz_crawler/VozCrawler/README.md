# Voz Crawler - Web Crawling Application

A powerful .NET 8 MVC web application for crawling data from various sources, featuring a Voz forum crawler module.

## Features

- **Modern MVC UI** with Bootstrap 5
- **Voz Forum Crawler Module**:
  - Crawl images from Voz forum threads
  - Crawl posts with user information and content
  - Download all images as a ZIP file
  - Real-time progress indication
  - Responsive design

## Prerequisites

- .NET 8 SDK
- Playwright browsers (for web scraping)

## Setup

1. **Install Playwright Browsers** (first time only):
   ```powershell
   cd voz_crawler/VozCrawler
   dotnet build
   pwsh bin/Debug/net8.0/playwright.ps1 install
   ```

2. **Run the application**:
   ```powershell
   dotnet run
   ```

3. **Access the application**:
   - Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

## Usage

### Home Page
The dashboard shows available crawler modules:
- **Voz Crawler**: Access the Voz forum crawler features

### Crawl Images
1. Navigate to **Voz Crawler** ? **Crawl Images**
2. Enter a Voz thread URL (e.g., `https://voz.vn/t/thread-name.123456/page-1`)
3. Click **Crawl Images**
4. View the results in a responsive grid
5. Click **Download All Images** to download all images as a ZIP file

### Crawl Posts
1. Navigate to **Voz Crawler** ? **Crawl Posts**
2. Enter a Voz thread URL
3. Click **Crawl Posts**
4. View all posts with:
   - User information (avatar, username, profile link)
   - Post timestamp
   - Post content
   - Embedded images

## API Endpoints

The application also exposes REST API endpoints:

### GET `/api/voz/crawl`
Crawl a Voz thread page
- Query Parameters:
  - `threadEndpoint`: Thread identifier
  - `page`: Page number

### POST `/api/voz/crawl`
Crawl a Voz thread page (POST)
- Body:
  ```json
  {
    "threadEndpoint": "thread-name.123456",
    "page": 1
  }
  ```

### GET `/api/voz/images`
Get only images from a thread page
- Query Parameters:
  - `threadEndpoint`: Thread identifier
  - `page`: Page number

## Technology Stack

- **Framework**: ASP.NET Core 8 MVC
- **UI**: Bootstrap 5 + Font Awesome
- **Web Scraping**: Microsoft Playwright
- **HTML Parsing**: HtmlAgilityPack

## Project Structure

```
VozCrawler/
??? Controllers/
?   ??? HomeController.cs          # Home page controller
?   ??? VozCrawlerController.cs    # Voz crawler controller
??? Models/
?   ??? VozModels.cs               # Data models
??? Services/
?   ??? IVozCrawlerService.cs      # Service interface
?   ??? VozCrawlerService.cs       # Crawler implementation
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml           # Dashboard
?   ??? VozCrawler/
?   ?   ??? CrawlImages.cshtml     # Image crawler page
?   ?   ??? CrawlPosts.cshtml      # Post crawler page
?   ??? Shared/
?       ??? _Layout.cshtml         # Main layout
??? Program.cs                     # Application entry point
```

## Features in Detail

### Image Crawler
- Parses Voz forum thread URLs automatically
- Extracts thread endpoint and page number
- Displays images in a responsive grid
- Supports lazy loading for better performance
- Downloads all images as a single ZIP file
- Error handling with user-friendly messages

### Post Crawler
- Displays complete post information
- Shows user avatars and profile links
- Formats timestamps in local time
- Displays post content with proper formatting
- Shows all images within posts
- Responsive card-based layout

### Download Feature
- Creates ZIP archive on the fly
- Downloads images in parallel
- Proper error handling for failed downloads
- Automatic file naming with timestamp
- Progress indication during download

## Future Enhancements

- Add support for multiple pages at once
- Implement caching for better performance
- Add user authentication and saved crawls
- Support for more forum platforms
- Advanced filtering and search options
- Export data in multiple formats (JSON, CSV, etc.)

## Notes

- The application uses Playwright with headless Chrome for web scraping
- First run may take longer as Playwright downloads browser binaries
- Images are temporarily stored in memory during download
- Large threads with many images may take time to process

## License

This project is for educational purposes only.
