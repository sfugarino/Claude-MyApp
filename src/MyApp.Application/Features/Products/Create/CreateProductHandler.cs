using MyApp.Application.Common;
using MyApp.Application.Features.Products.Create;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Application.Features.Products.Create;

public class CreateProductHandler
{
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IRepository<Product> productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<object>> Handle(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var existingProduct = await _productRepository.GetAllAsync();
        if (existingProduct.Any(p => p.Name == command.Name))
        {
            return Result<object>.Failure("A product with this name already exists");
        }

        var product = new Product(command.Name, command.Description, command.Price, command.StockQuantity);
        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return Result<object>.Success(new { product.Id }, "Product created successfully");
    }
}