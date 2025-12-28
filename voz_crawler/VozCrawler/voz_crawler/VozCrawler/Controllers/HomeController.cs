using Microsoft.AspNetCore.Mvc;

namespace VozCrawler.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
