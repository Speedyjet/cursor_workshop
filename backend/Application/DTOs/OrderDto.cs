
namespace Orders.Workshop.Application.DTOs;

public class OrderDto
{
    public string Id { get; set; } = default!;
    public string Number { get; set; } = default!;
    public string Status { get; set; } = default!;
    public DateTime UpdatedAt { get; set; }
    public string Customer { get; set; } = default!;
}
