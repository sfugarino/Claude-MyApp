using MyApp.Application.Common;
using MyApp.Application.Features.Products.List;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Application.Features.Products.List;

public class ListProductsHandler
{
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ListProductsHandler(IRepository<Product> productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginationResponse<object>> Handle(ListProductsQuery query, CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync();

        var totalCount = products.Count();
        var items = products
            .OrderByDescending(p => p.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsAvailable = p.IsAvailable,
                CreatedAt = p.CreatedAt
            })
            .ToList();

        return new PaginationResponse<object>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }
}