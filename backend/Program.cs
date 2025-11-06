
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Orders.Workshop.Infrastructure.Mongo;
using Orders.Workshop.Application.Queries;
using Orders.Workshop.Application.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS to allow frontend requests
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Simple DI: InMemory repository for workshop
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

var app = builder.Build();

// Enable CORS (must be before UseSwagger and endpoints)
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/orders/ready-to-ship", async (int hours, IOrderRepository repo, CancellationToken ct) =>
{
    var now = DateTime.UtcNow;
    var from = now.AddHours(-Math.Abs(hours));
    var items = await repo.GetReadyToShipAsync(from, ct);
    var dtos = items.Select(o => new OrderDto
    {
        Id = o.Id,
        Number = o.Number,
        Status = o.Status,
        UpdatedAt = o.UpdatedAt,
        Customer = o.Customer
    });
    return Results.Ok(dtos);
})
.WithName("GetReadyToShipOrders");

app.Run();
