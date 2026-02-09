using AdventureWorks.Domain.Entities;
using AdventureWorks.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.IntegrationTests.Data;

/// <summary>
/// Integration tests for ApplicationDbContext functionality
/// </summary>
public class ApplicationDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_ShouldPersistProduct()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var product = Product.Create(
            "Integration Test Product",
            "ITP-001",
            12.00m,
            24.00m,
            120,
            60,
            DateTime.UtcNow);

        // Act
        await context.SaveChangesAsync();
        var savedProduct = await context.Products.FirstOrDefaultAsync();

        // Assert
        savedProduct.Should().NotBeNull();
    }

    [Fact]
    public async Task Products_ShouldBeQueryable()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        // Act
        var products = context.Products.ToList();

        // Assert
        products.Should().NotBeNull();
    }
}
