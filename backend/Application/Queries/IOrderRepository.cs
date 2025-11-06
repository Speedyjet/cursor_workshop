
using Orders.Workshop.Domain;

namespace Orders.Workshop.Application.Queries;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetReadyToShipAsync(DateTime fromUtc, CancellationToken ct);
}
