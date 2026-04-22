namespace MyApp.Application.Features.Products.Create;

public record CreateProductEndpoint
{
    public record CreateProductResponse(bool Success, string Message, Guid? ProductId);
}