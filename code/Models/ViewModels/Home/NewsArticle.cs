using System.Text.Json.Serialization;

namespace Koi.Web.Models;

[JsonConverter(typeof(JsonStringEnumConverter<NewsCategory>))]
public enum NewsCategory { NEWS, MEDIA }

public class NewsArticle
{
    public Guid Id { get; init; }

    public string Title { get; init; } = "";

    public NewsCategory Category { get; init; } = NewsCategory.NEWS;

    public DateOnly Date { get; init; }

    public string Image { get; init; } = "";

    public string BannerImage { get; init; } = "";

    public string HomeImage { get; init; } = "";

    public string? VideoId { get; init; }

    public string BodyHtml { get; init; } = "";

    public bool IsFeatured { get; init; }

    public bool ShowOnHome { get; init; }

    public int HomeOrder { get; init; }
}
