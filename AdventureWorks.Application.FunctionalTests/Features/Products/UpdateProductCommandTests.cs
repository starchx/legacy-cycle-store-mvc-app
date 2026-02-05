using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Features.Products.Commands.UpdateProduct;
using AdventureWorks.Application.FunctionalTests.Common;
using AdventureWorks.Domain.Entities;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;

namespace AdventureWorks.Application.FunctionalTests.Features.Products;

public class UpdateProductCommandTests : TestBase
{
    [Fact]
    public async Task Handle_ShouldUpdateProduct_WhenValidCommandProvided()
    {
        // Arrange
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Original Product",
            ProductNumber = "OP-001",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };
        
        var products = new List<Product> { existingProduct };
        
        MockDbContext.Setup(x => x.Products)
            .ReturnsDbSet(products);
        
        MockDbContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new UpdateProductCommand
        {
            Id = existingProduct.Id,
            Name = "Updated Product",
            ProductNumber = "UP-001",
            Color = "Blue",
            StandardCost = 120.00m,
            ListPrice = 180.00m,
            Size = "L"
        };

        var handler = new UpdateProductCommandHandler(MockDbContext.Object);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        existingProduct.Name.Should().Be("Updated Product");
        existingProduct.ProductNumber.Should().Be("UP-001");
        existingProduct.Color.Should().Be("Blue");
        existingProduct.ListPrice.Should().Be(180.00m);
        
        MockDbContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        // Arrange
        var products = new List<Product>();
        
        MockDbContext.Setup(x => x.Products)
            .ReturnsDbSet(products);

        var command = new UpdateProductCommand
        {
            Id = 999,
            Name = "Updated Product",
            ProductNumber = "UP-001",
            StandardCost = 120.00m,
            ListPrice = 180.00m
        };

        var handler = new UpdateProductCommandHandler(MockDbContext.Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            async () => await handler.Handle(command, CancellationToken.None)
        );
    }
}
