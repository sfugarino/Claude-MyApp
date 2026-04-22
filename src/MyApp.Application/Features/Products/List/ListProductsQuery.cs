namespace MyApp.Application.Features.Products.List;

public class ListProductsQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}