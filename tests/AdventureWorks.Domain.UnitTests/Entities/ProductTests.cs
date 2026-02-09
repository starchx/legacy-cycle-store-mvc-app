using AdventureWorks.Domain.Entities;
using AdventureWorks.Domain.Events;
using FluentAssertions;

namespace AdventureWorks.Domain.UnitTests.Entities;

public class ProductTests
{
    [Fact]
    public void Create_ShouldCreateProductWithValidData()
    {
        // Arrange
        var name = "Test Product";
        var productNumber = "TP-001";
        var standardCost = 10.00m;
        var listPrice = 20.00m;
        short safetyStockLevel = 100;
        short reorderPoint = 50;
        var sellStartDate = DateTime.UtcNow;

        // Act
        var product = Product.Create(name, productNumber, standardCost, listPrice, safetyStockLevel, reorderPoint, sellStartDate);

        // Assert
        product.Name.Should().Be(name);
        product.ProductNumber.Should().Be(productNumber);
        product.StandardCost.Should().Be(standardCost);
        product.ListPrice.Should().Be(listPrice);
        product.DomainEvents.Should().ContainSingle(e => e is ProductCreatedEvent);
    }

    [Fact]
    public void Create_ShouldThrowException_WhenNameIsEmpty()
    {
        // Act & Assert
        var act = () => Product.Create("", "TP-001", 10.00m, 20.00m, 100, 50, DateTime.UtcNow);
        act.Should().Throw<ArgumentException>().WithMessage("*name*");
    }

    [Fact]
    public void UpdatePrice_ShouldUpdateListPrice()
    {
        // Arrange
        var product = Product.Create("Test", "TP-001", 10.00m, 20.00m, 100, 50, DateTime.UtcNow);
        var newPrice = 25.00m;

        // Act
        product.UpdatePrice(newPrice);

        // Assert
        product.ListPrice.Should().Be(newPrice);
    }

    [Fact]
    public void Discontinue_ShouldSetDiscontinuedDate()
    {
        // Arrange
        var product = Product.Create("Test", "TP-001", 10.00m, 20.00m, 100, 50, DateTime.UtcNow);

        // Act
        product.Discontinue();

        // Assert
        product.DiscontinuedDate.Should().NotBeNull();
        product.SellEndDate.Should().NotBeNull();
    }
}
