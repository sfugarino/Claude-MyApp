namespace MyApp.Application.Features.Products.List;

public record ListProductsEndpoint
{
    public record ListProductsDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        int StockQuantity,
        bool IsAvailable,
        DateTime CreatedAt
    );
}