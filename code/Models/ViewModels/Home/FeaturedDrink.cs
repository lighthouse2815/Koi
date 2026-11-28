namespace Koi.Web.Models;

public class FeaturedDrink
{
    public Guid Id { get; init; }

    public string Name { get; init; } = "";

    public string Image { get; init; } = "";

    public string BackgroundImage { get; init; } = "";

    public int SortOrder { get; init; }
}
