using System.Text.Json;
using Koi.Web.Models;

namespace Koi.Web.Presentation;

internal static class PublicContent
{
    private sealed record Catalog(
        StoreCity[] Locations,
        Store[] Stores,
        NewsArticle[] News,
        FeaturedDrink[] FeaturedDrinks,
        Menu[] Menus);

    private static readonly Catalog Content = Load();
    private static readonly Store[] Stores = Content.Stores.OrderBy(store => store.SortOrder).ThenBy(store => store.Id).ToArray();
    private static readonly StoreCity[] Locations = Content.Locations.OrderBy(city => city.SortOrder).ThenBy(city => city.Id).ToArray();
    private static readonly NewsArticle[] News = Content.News.OrderByDescending(article => article.Date).ThenByDescending(article => article.Id).ToArray();

    public static IReadOnlyList<Store> OrderingBranches { get; } =
        Array.AsReadOnly(Stores.Where(store => store.AcceptsOrders).OrderBy(store => store.Name).ToArray());

    public static IReadOnlyList<Menu> Menus { get; } = Array.AsReadOnly(Content.Menus);

    public static IReadOnlyList<FeaturedDrink> FeaturedDrinks { get; } =
        Array.AsReadOnly(Content.FeaturedDrinks.OrderBy(drink => drink.SortOrder).ThenBy(drink => drink.Id).ToArray());

    public static IReadOnlyList<NewsArticle> HomeNews { get; } =
        Array.AsReadOnly(Content.News.Where(article => article.ShowOnHome)
            .OrderBy(article => article.HomeOrder).ThenByDescending(article => article.Date).Take(6).ToArray());

    public static NewsArticle? GetArticle(Guid id) => Array.Find(News, article => article.Id == id);

    public static NewsViewModel GetNews(string? category, int page)
    {
        category = category?.ToUpperInvariant();
        if (category is not ("NEWS" or "MEDIA"))
            category = null;

        var categoryFilter = category is null ? (NewsCategory?)null : Enum.Parse<NewsCategory>(category);
        var featured = Array.Find(News, article => article.IsFeatured) ?? News.FirstOrDefault();
        var articles = News.Where(article =>
            article.Id != featured?.Id && (categoryFilter is null || article.Category == categoryFilter)).ToArray();

        const int pageSize = 5;
        var pageCount = Math.Max(1, (int)Math.Ceiling(articles.Length / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);
        return new NewsViewModel(featured, articles.Skip((page - 1) * pageSize).Take(pageSize).ToArray(), category, page, pageCount);
    }

    public static StoreViewModel GetStores(Guid locationId, int page, string brandName, string brandLogo)
    {
        if (!Locations.Any(city => city.Id == locationId))
            locationId = Guid.Empty;

        var stores = locationId == Guid.Empty ? Stores : Stores.Where(store => store.CityId == locationId).ToArray();
        const int pageSize = 9;
        var pageCount = Math.Max(1, (int)Math.Ceiling(stores.Length / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);
        return new StoreViewModel(
            Array.AsReadOnly(Locations),
            stores.Skip((page - 1) * pageSize).Take(pageSize).ToArray(),
            brandName, brandLogo, locationId, page, pageCount);
    }

    private static Catalog Load()
    {
        using var stream = typeof(PublicContent).Assembly.GetManifestResourceStream("Koi.Web.Presentation.PublicContent.json")
            ?? throw new InvalidOperationException("Public content is missing.");
        return JsonSerializer.Deserialize<Catalog>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException("Public content is empty.");
    }
}
