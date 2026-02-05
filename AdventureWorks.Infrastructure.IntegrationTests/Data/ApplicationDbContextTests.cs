using AdventureWorks.Domain.Entities;
using AdventureWorks.Infrastructure.IntegrationTests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.IntegrationTests.Data;

public class ApplicationDbContextTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public ApplicationDbContextTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldPersistProduct_WhenProductIsAdded()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            Color = "Red",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "M",
            Weight = 10.5m,
            ProductSubcategoryId = 1,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        // Act
        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Assert
        var savedProduct = await _fixture.Context.Products
            .FirstOrDefaultAsync(p => p.ProductNumber == "TP-001");
        
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Test Product");
        savedProduct.ListPrice.Should().Be(150.00m);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldUpdateProduct_WhenProductIsModified()
    {
        // Arrange
        var product = new Product
        {
            Name = "Original Product",
            ProductNumber = "OP-002",
            Color = "Blue",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "M",
            Weight = 10.5m,
            ProductSubcategoryId = 1,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act
        product.UpdatePrice(250.00m, 200.00m); // ListPrice must be >= StandardCost
        await _fixture.Context.SaveChangesAsync();

        // Assert
        var updatedProduct = await _fixture.Context.Products
            .FirstOrDefaultAsync(p => p.ProductNumber == "OP-002");
        
        updatedProduct.Should().NotBeNull();
        updatedProduct!.StandardCost.Should().Be(200.00m);
        updatedProduct.ListPrice.Should().Be(250.00m);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldDeleteProduct_WhenProductIsRemoved()
    {
        // Arrange
        var product = new Product
        {
            Name = "To Delete Product",
            ProductNumber = "TD-003",
            Color = "Green",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "M",
            Weight = 10.5m,
            ProductSubcategoryId = 1,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act
        _fixture.Context.Products.Remove(product);
        await _fixture.Context.SaveChangesAsync();

        // Assert
        var deletedProduct = await _fixture.Context.Products
            .FirstOrDefaultAsync(p => p.ProductNumber == "TD-003");
        
        deletedProduct.Should().BeNull();
    }
}
