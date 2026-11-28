using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Koi.Web.Models;
using Koi.Web.Services;
using Koi.Web.Presentation;

namespace Koi.Web.Controllers;

public class HomeController(CategoryService categoryService, IConfiguration configuration) : Controller
{
    public async Task<IActionResult> Index()
    {
        var categories = await categoryService.GetListAsync(forHome: true);
        return View(new HomeViewModel(PublicContent.HomeNews, categories));
    }

    public async Task<IActionResult> OurTea()
    {
        var categories = await categoryService.GetListAsync(includeDrinks: true);
        return View(new OurTeaViewModel(categories, PublicContent.FeaturedDrinks));
    }

    public IActionResult Menu() => View(PublicContent.Menus);

    public IActionResult News(string? category, int page = 1) => View(PublicContent.GetNews(category, page));

    public IActionResult NewsDetail(Guid id)
    {
        var article = PublicContent.GetArticle(id);
        return article == null ? NotFound() : View(article);
    }

    public IActionResult Store(Guid s = default, int page = 1)
    {
        var brandName = configuration["Brand:Name"]
            ?? throw new InvalidOperationException("Configure Brand:Name.");
        var brandLogo = configuration["Brand:Logo"]
            ?? throw new InvalidOperationException("Configure Brand:Logo.");
        return View(PublicContent.GetStores(s, page, brandName, brandLogo));
    }

    public IActionResult Impact() => View();

    public IActionResult Responsibility() => View();

    public IActionResult Precision() => View();

    public IActionResult People() => View();

    public IActionResult Connections() => View();

    public IActionResult Contact() => View();

    public IActionResult About() => View();

    public IActionResult Recruit() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
