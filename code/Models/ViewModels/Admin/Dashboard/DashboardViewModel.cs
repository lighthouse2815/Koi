namespace Koi.Web.Models;

public record DashboardViewModel(
    int OrderCount,
    int DrinkCount,
    IReadOnlyList<DashboardOrderDay> OrderActivity,
    IReadOnlyList<DashboardOrder> RecentOrders);

public record DashboardOrderDay(DateOnly Date, int Count);

public record DashboardOrder(Guid Id, string CustomerName, DateTime CreatedAt, OrderStatus Status);
