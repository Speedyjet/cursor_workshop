
using Orders.Workshop.Application.Queries;
using Orders.Workshop.Domain;

namespace Orders.Workshop.Infrastructure.Mongo;

// InMemory stub for workshop. Replace with real Mongo repo later.
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new()
    {
        new Order { Number = "ORD-1001", Status = "ReadyToShip", UpdatedAt = DateTime.UtcNow.AddHours(-2), Customer = "Acme" },
        new Order { Number = "ORD-1002", Status = "Draft",       UpdatedAt = DateTime.UtcNow.AddHours(-30), Customer = "Beta" },
        new Order { Number = "ORD-1003", Status = "ReadyToShip", UpdatedAt = DateTime.UtcNow.AddHours(-20), Customer = "Delta" },
        new Order { Number = "ORD-1004", Status = "Shipped",     UpdatedAt = DateTime.UtcNow.AddHours(-1),  Customer = "Acme" }
    };

    public Task<IReadOnlyList<Order>> GetReadyToShipAsync(DateTime fromUtc, CancellationToken ct)
    {
        var result = _orders
            .Where(o => o.Status == "ReadyToShip" && o.UpdatedAt >= fromUtc)
            .OrderByDescending(o => o.UpdatedAt)
            .ToList();
        return Task.FromResult((IReadOnlyList<Order>)result);
    }
}
