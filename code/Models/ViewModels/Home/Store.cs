namespace Koi.Web.Models;

public class Store
{
    public Guid Id { get; init; }

    public string Name { get; init; } = "";

    public string Phone { get; init; } = "";

    public string Hours { get; init; } = "";

    public string Address { get; init; } = "";

    public Guid? CityId { get; init; }

    public string Photo { get; init; } = "";

    public string NavigationUrl { get; init; } = "";

    public bool AcceptsOrders { get; init; }

    public int SortOrder { get; init; }
}
