using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Products.Create;

public class CreateProductCommand
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}