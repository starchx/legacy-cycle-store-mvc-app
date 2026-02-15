using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;
using CycleStore.Infrastructure.Data;
using CycleStore.Infrastructure.Data.Interceptors;
using CycleStore.Infrastructure.Data.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CycleStore.Infrastructure.Tests.Data.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly CycleStoreDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<CycleStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        // Mock the interceptor for testing
        var mockInterceptor = new Mock<AuditableEntityInterceptor>();

        _context = new CycleStoreDbContext(options, mockInterceptor.Object);
        _repository = new ProductRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region Add Tests

    [Fact]
    public async Task AddAsync_WithValidProduct_ShouldAddToDatabase()
    {
        // Arrange
        var product = CreateTestProduct(1, "Test Bike", "TB-001");

        // Act
        await _repository.AddAsync(product);

        // Assert
        var savedProduct = await _context.Products.FindAsync(product.Id);
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Test Bike");
    }

    [Fact]
    public async Task AddAsync_WithNull_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _repository.AddAsync(null!));
    }

    #endregion

    #region Get Tests

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnProduct()
    {
        // Arrange
        var product = CreateTestProduct(1, "Test Bike", "TB-001");
        await _repository.AddAsync(product);

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Test Bike");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByProductNumberAsync_WithExistingNumber_ShouldReturnProduct()
    {
        // Arrange
        var product = CreateTestProduct(1, "Test Bike", "TB-001");
        await _repository.AddAsync(product);

        // Act
        var result = await _repository.GetByProductNumberAsync("TB-001");

        // Assert
        result.Should().NotBeNull();
        result!.ProductNumber.Value.Should().Be("TB-001");
    }

    [Fact]
    public async Task GetByProductNumberAsync_WithNonExistingNumber_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByProductNumberAsync("NONEXISTENT");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleProducts_ShouldReturnAllOrderedByName()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Zebra Bike", "ZB-001"));
        await _repository.AddAsync(CreateTestProduct(2, "Alpha Bike", "AB-001"));
        await _repository.AddAsync(CreateTestProduct(3, "Beta Bike", "BB-001"));

        // Act
        var results = await _repository.GetAllAsync();

        // Assert
        results.Should().HaveCount(3);
        results.First().Name.Should().Be("Alpha Bike");
        results.Last().Name.Should().Be("Zebra Bike");
    }

    [Fact]
    public async Task GetActiveProductsAsync_ShouldReturnOnlyActiveProducts()
    {
        // Arrange
        var activeProduct = CreateTestProduct(1, "Active Bike", "AB-001");
        await _repository.AddAsync(activeProduct);

        var futureProduct = CreateTestProduct(2, "Future Bike", "FB-001",
            sellStartDate: DateTime.UtcNow.AddDays(10));
        await _repository.AddAsync(futureProduct);

        var discontinuedProduct = CreateTestProduct(3, "Old Bike", "OB-001");
        await _context.Products.AddAsync(discontinuedProduct);
        await _context.SaveChangesAsync();
        discontinuedProduct.Discontinue();
        await _repository.UpdateAsync(discontinuedProduct);

        // Act
        var results = await _repository.GetActiveProductsAsync();

        // Assert
        results.Should().HaveCount(1);
        results.First().Name.Should().Be("Active Bike");
    }

    [Fact]
    public async Task GetBySubcategoryIdAsync_ShouldReturnProductsInSubcategory()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Bike 1", "B1-001", subcategoryId: 1));
        await _repository.AddAsync(CreateTestProduct(2, "Bike 2", "B2-001", subcategoryId: 1));
        await _repository.AddAsync(CreateTestProduct(3, "Bike 3", "B3-001", subcategoryId: 2));

        // Act
        var results = await _repository.GetBySubcategoryIdAsync(1);

        // Assert
        results.Should().HaveCount(2);
        results.All(p => p.ProductSubcategoryId == 1).Should().BeTrue();
    }

    [Fact]
    public async Task GetByColorAsync_ShouldReturnProductsWithMatchingColor()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Red Bike", "RB-001", color: "Red"));
        await _repository.AddAsync(CreateTestProduct(2, "Blue Bike", "BB-001", color: "Blue"));
        await _repository.AddAsync(CreateTestProduct(3, "Red Car", "RC-001", color: "Red"));

        // Act
        var results = await _repository.GetByColorAsync("Red");

        // Assert
        results.Should().HaveCount(2);
        results.All(p => p.Color == "Red").Should().BeTrue();
    }

    [Fact]
    public async Task GetByColorAsync_ShouldBeCaseInsensitive()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Red Bike", "RB-001", color: "Red"));

        // Act
        var results = await _repository.GetByColorAsync("red");

        // Assert
        results.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByPriceRangeAsync_ShouldReturnProductsInRange()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Cheap", "C-001", standardCost: 50m, listPrice: 75m));
        await _repository.AddAsync(CreateTestProduct(2, "Medium", "M-001", standardCost: 200m, listPrice: 300m));
        await _repository.AddAsync(CreateTestProduct(3, "Expensive", "E-001", standardCost: 800m, listPrice: 1200m));

        // Act
        var results = await _repository.GetByPriceRangeAsync(100m, 500m);

        // Assert
        results.Should().HaveCount(1);
        results.First().Name.Should().Be("Medium");
    }

    [Fact]
    public async Task SearchByNameAsync_ShouldReturnMatchingProducts()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Mountain Bike Elite", "MB-001"));
        await _repository.AddAsync(CreateTestProduct(2, "Road Bike Pro", "RB-001"));
        await _repository.AddAsync(CreateTestProduct(3, "Mountain Bike Basic", "MB-002"));

        // Act
        var results = await _repository.SearchByNameAsync("Mountain");

        // Assert
        results.Should().HaveCount(2);
        results.All(p => p.Name.Contains("Mountain")).Should().BeTrue();
    }

    [Fact]
    public async Task SearchByNameAsync_ShouldBeCaseInsensitive()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Mountain Bike Elite", "MB-001"));

        // Act
        var results = await _repository.SearchByNameAsync("mountain");

        // Assert
        results.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetDiscontinuedProductsAsync_ShouldReturnOnlyDiscontinuedProducts()
    {
        // Arrange
        var activeProduct = CreateTestProduct(1, "Active", "A-001");
        await _repository.AddAsync(activeProduct);

        var discontinuedProduct = CreateTestProduct(2, "Discontinued", "D-001");
        await _context.Products.AddAsync(discontinuedProduct);
        await _context.SaveChangesAsync();
        discontinuedProduct.Discontinue();
        await _repository.UpdateAsync(discontinuedProduct);

        // Act
        var results = await _repository.GetDiscontinuedProductsAsync();

        // Assert
        results.Should().HaveCount(1);
        results.First().Name.Should().Be("Discontinued");
        results.First().IsDiscontinued.Should().BeTrue();
    }

    #endregion

    #region Existence Tests

    [Fact]
    public async Task ProductNumberExistsAsync_WithExistingNumber_ShouldReturnTrue()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Test", "TB-001"));

        // Act
        var exists = await _repository.ProductNumberExistsAsync("TB-001");

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ProductNumberExistsAsync_WithNonExistingNumber_ShouldReturnFalse()
    {
        // Act
        var exists = await _repository.ProductNumberExistsAsync("NONEXISTENT");

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ProductNumberExistsAsync_WithExcludedId_ShouldExcludeProduct()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Test", "TB-001"));

        // Act
        var exists = await _repository.ProductNumberExistsAsync("TB-001", excludeProductId: 1);

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ProductNameExistsAsync_WithExistingName_ShouldReturnTrue()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Test Bike", "TB-001"));

        // Act
        var exists = await _repository.ProductNameExistsAsync("Test Bike");

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ProductNameExistsAsync_ShouldBeCaseInsensitive()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Test Bike", "TB-001"));

        // Act
        var exists = await _repository.ProductNameExistsAsync("test bike");

        // Assert
        exists.Should().BeTrue();
    }

    #endregion

    #region Update and Delete Tests

    [Fact]
    public async Task UpdateAsync_WithModifiedProduct_ShouldUpdateDatabase()
    {
        // Arrange
        var product = CreateTestProduct(1, "Original Name", "TB-001");
        await _repository.AddAsync(product);

        // Modify the product
        var retrievedProduct = await _repository.GetByIdAsync(1);
        retrievedProduct!.UpdateName("Updated Name");

        // Act
        await _repository.UpdateAsync(retrievedProduct);

        // Assert
        var updated = await _repository.GetByIdAsync(1);
        updated!.Name.Should().Be("Updated Name");
    }

    [Fact]
    public async Task DeleteAsync_WithExistingProduct_ShouldRemoveFromDatabase()
    {
        // Arrange
        var product = CreateTestProduct(1, "Test", "TB-001");
        await _repository.AddAsync(product);

        var retrievedProduct = await _repository.GetByIdAsync(1);

        // Act
        await _repository.DeleteAsync(retrievedProduct!);

        // Assert
        var deleted = await _repository.GetByIdAsync(1);
        deleted.Should().BeNull();
    }

    #endregion

    #region Pagination Tests

    [Fact]
    public async Task GetCountAsync_ShouldReturnTotalCount()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Bike 1", "B1-001"));
        await _repository.AddAsync(CreateTestProduct(2, "Bike 2", "B2-001"));
        await _repository.AddAsync(CreateTestProduct(3, "Bike 3", "B3-001"));

        // Act
        var count = await _repository.GetCountAsync();

        // Assert
        count.Should().Be(3);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            await _repository.AddAsync(CreateTestProduct(i, $"Bike {i:D2}", $"B{i:D2}-001"));
        }

        // Act
        var page1 = await _repository.GetPagedAsync(1, 3);
        var page2 = await _repository.GetPagedAsync(2, 3);

        // Assert
        page1.Should().HaveCount(3);
        page2.Should().HaveCount(3);
        page1.First().Name.Should().Be("Bike 01");
        page2.First().Name.Should().Be("Bike 04");
    }

    [Fact]
    public async Task GetPagedAsync_WithInvalidPageNumber_ShouldDefaultToPage1()
    {
        // Arrange
        await _repository.AddAsync(CreateTestProduct(1, "Bike 1", "B1-001"));

        // Act
        var results = await _repository.GetPagedAsync(-1, 10);

        // Assert
        results.Should().HaveCount(1);
    }

    #endregion

    #region Helper Methods

    private Product CreateTestProduct(
        int id,
        string name,
        string productNumber,
        bool makeFlag = true,
        bool finishedGoodsFlag = true,
        string? color = "Black",
        short safetyStockLevel = 100,
        short reorderPoint = 150,
        decimal standardCost = 100m,
        decimal listPrice = 150m,
        int? subcategoryId = null,
        DateTime? sellStartDate = null,
        DateTime? sellEndDate = null)
    {
        return Product.Create(
            id,
            name,
            productNumber,
            makeFlag,
            finishedGoodsFlag,
            color,
            safetyStockLevel,
            reorderPoint,
            standardCost,
            listPrice,
            null, // size
            null, // sizeUnitMeasureCode
            null, // weight
            null, // weightUnitMeasureCode
            1, // daysToManufacture
            ProductLine.Road,
            ProductClass.High,
            ProductStyle.Universal,
            subcategoryId,
            finishedGoodsFlag ? 1 : (int?)null, // productModelId
            sellStartDate,
            sellEndDate);
    }

    #endregion
}
