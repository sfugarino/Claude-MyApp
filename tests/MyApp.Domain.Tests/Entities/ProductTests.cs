using FluentAssertions;
using MyApp.Domain.Entities;
using Xunit;

namespace MyApp.Domain.Tests.Entities;

public class ProductTests
{
    [Fact]
    public void Create_Product_ShouldSetCorrectProperties()
    {
        // Arrange
        var name = "Test Product";
        var description = "Test Description";
        var price = 19.99m;
        var stockQuantity = 100;

        // Act
        var product = new Product(name, description, price, stockQuantity);

        // Assert
        product.Name.Should().Be(name);
        product.Description.Should().Be(description);
        product.Price.Should().Be(price);
        product.StockQuantity.Should().Be(stockQuantity);
        product.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateCorrectProperties()
    {
        // Arrange
        var product = new Product("Original Name", "Original Description", 19.99m, 100);

        // Act
        product.UpdateDetails("Updated Name", "Updated Description", 29.99m);

        // Assert
        product.Name.Should().Be("Updated Name");
        product.Description.Should().Be("Updated Description");
        product.Price.Should().Be(29.99m);
    }

    [Fact]
    public void UpdateStock_ShouldUpdateStockAndAvailability()
    {
        // Arrange
        var product = new Product("Test Product", "Test Description", 19.99m, 50);

        // Act
        product.UpdateStock(0);

        // Assert
        product.StockQuantity.Should().Be(0);
        product.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public void UpdateStock_WhenRestocking_ShouldUpdateAvailability()
    {
        // Arrange
        var product = new Product("Test Product", "Test Description", 19.99m, 0);
        product.UpdateStock(0);

        // Act
        product.UpdateStock(10);

        // Assert
        product.StockQuantity.Should().Be(10);
        product.IsAvailable.Should().BeTrue();
    }
}