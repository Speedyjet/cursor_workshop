
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Orders.Workshop.Infrastructure.Mongo;
using Xunit;

namespace Orders.Workshop.Tests.ApplicationTests;

public class GetReadyToShipOrdersTests
{
    [Fact]
    public async Task Returns_orders_ready_to_ship_within_window()
    {
        var repo = new InMemoryOrderRepository();
        var from = DateTime.UtcNow.AddHours(-24);
        var items = await repo.GetReadyToShipAsync(from, CancellationToken.None);
        items.Should().NotBeNull();
        items.Should().OnlyContain(o => o.Status == "ReadyToShip" && o.UpdatedAt >= from);
    }

    [Fact]
    public async Task Returns_empty_when_none_in_window()
    {
        var repo = new InMemoryOrderRepository();
        var from = DateTime.UtcNow.AddMinutes(1);
        var items = await repo.GetReadyToShipAsync(from, CancellationToken.None);
        items.Should().BeEmpty();
    }
}
