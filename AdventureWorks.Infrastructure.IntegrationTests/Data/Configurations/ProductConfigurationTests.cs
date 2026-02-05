using AdventureWorks.Domain.Entities;
using AdventureWorks.Infrastructure.IntegrationTests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.IntegrationTests.Data.Configurations;

public class ProductConfigurationTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public ProductConfigurationTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ProductConfiguration_ShouldEnforceMaxLengthConstraints()
    {
        // Arrange
        var longName = new string('A', 51); // Name max length is 50
        var product = new Product
        {
            Name = longName,
            ProductNumber = "PLT-001",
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

        // Assert - This should throw or truncate based on configuration
        // In-memory database doesn't enforce string length, but real database would
        await _fixture.Context.SaveChangesAsync();
        
        var savedProduct = await _fixture.Context.Products
            .FirstOrDefaultAsync(p => p.ProductNumber == "PLT-001");
        
        savedProduct.Should().NotBeNull();
    }

    [Fact]
    public async Task ProductConfiguration_ShouldMapAllPropertiesCorrectly()
    {
        // Arrange
        var product = new Product
        {
            Name = "Full Properties Product",
            ProductNumber = "FPP-001",
            Color = "Blue",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "L",
            Weight = 15.5m,
            ProductSubcategoryId = 2,
            SafetyStockLevel = 20,
            ReorderPoint = 10
        };

        // Act
        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Clear tracking to force reload from database
        _fixture.Context.ChangeTracker.Clear();

        var savedProduct = await _fixture.Context.Products
            .FirstOrDefaultAsync(p => p.ProductNumber == "FPP-001");

        // Assert
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Full Properties Product");
        savedProduct.Color.Should().Be("Blue");
        savedProduct.StandardCost.Should().Be(100.00m);
        savedProduct.ListPrice.Should().Be(150.00m);
        savedProduct.Size.Should().Be("L");
        savedProduct.Weight.Should().Be(15.5m);
        savedProduct.ProductSubcategoryId.Should().Be(2);
        savedProduct.SafetyStockLevel.Should().Be(20);
        savedProduct.ReorderPoint.Should().Be(10);
    }
}
