
namespace Orders.Workshop.Domain;

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Number { get; set; } = "ORD-0000";
    public string Status { get; set; } = "Draft";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string Customer { get; set; } = "Acme";
}
