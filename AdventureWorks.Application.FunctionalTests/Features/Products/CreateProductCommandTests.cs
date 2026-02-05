using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Application.FunctionalTests.Common;
using AdventureWorks.Domain.Entities;
using FluentAssertions;
using Moq;

namespace AdventureWorks.Application.FunctionalTests.Features.Products;

public class CreateProductCommandTests : TestBase
{
    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenValidCommandProvided()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            Color = "Red",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "M",
            ProductSubcategoryId = 1,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        var products = new List<Product>();
        var mockProductsDbSet = CreateMockDbSet(products);
        
        MockDbContext.Setup(x => x.Products).Returns(mockProductsDbSet.Object);
        
        Product? capturedProduct = null;
        mockProductsDbSet.Setup(x => x.Add(It.IsAny<Product>()))
            .Callback<Product>(p => 
            {
                p.Id = 1; // Simulate database generated ID
                capturedProduct = p;
            });
        
        MockDbContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CreateProductCommandHandler(MockDbContext.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeGreaterThan(0);
        capturedProduct.Should().NotBeNull();
        capturedProduct!.Name.Should().Be(command.Name);
        capturedProduct.ProductNumber.Should().Be(command.ProductNumber);
        capturedProduct.Color.Should().Be(command.Color);
        capturedProduct.StandardCost.Should().Be(command.StandardCost);
        capturedProduct.ListPrice.Should().Be(command.ListPrice);
        
        MockDbContext.Verify(x => x.Products.Add(It.IsAny<Product>()), Times.Once);
        MockDbContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenNameIsEmpty()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "",
            ProductNumber = "TP-001",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        var validator = new CreateProductCommandValidator();

        // Act
        var validationResult = await validator.ValidateAsync(command);

        // Assert
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenListPriceIsNegative()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            StandardCost = 100.00m,
            ListPrice = -50.00m,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        var validator = new CreateProductCommandValidator();

        // Act
        var validationResult = await validator.ValidateAsync(command);

        // Assert
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.PropertyName == "ListPrice");
    }
}
