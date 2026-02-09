using AdventureWorks.Domain.Entities;
using Shouldly;

namespace AdventureWorks.Domain.UnitTests.Entities;

[TestFixture]
public class ProductTests
{
    [Test]
    public void IsCurrentlyAvailable_WhenSellStartDateIsInFuture_ReturnsFalse()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            SafetyStockLevel = 100,
            ReorderPoint = 50,
            StandardCost = 10.00m,
            ListPrice = 20.00m,
            DaysToManufacture = 5,
            SellStartDate = DateTime.UtcNow.AddDays(1),
            SellEndDate = null
        };

        // Act
        var result = product.IsCurrentlyAvailable();

        // Assert
        result.ShouldBeFalse();
    }

    [Test]
    public void IsCurrentlyAvailable_WhenSellEndDateHasPassed_ReturnsFalse()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            SafetyStockLevel = 100,
            ReorderPoint = 50,
            StandardCost = 10.00m,
            ListPrice = 20.00m,
            DaysToManufacture = 5,
            SellStartDate = DateTime.UtcNow.AddDays(-10),
            SellEndDate = DateTime.UtcNow.AddDays(-1)
        };

        // Act
        var result = product.IsCurrentlyAvailable();

        // Assert
        result.ShouldBeFalse();
    }

    [Test]
    public void IsCurrentlyAvailable_WhenInValidPeriod_ReturnsTrue()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            SafetyStockLevel = 100,
            ReorderPoint = 50,
            StandardCost = 10.00m,
            ListPrice = 20.00m,
            DaysToManufacture = 5,
            SellStartDate = DateTime.UtcNow.AddDays(-1),
            SellEndDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = product.IsCurrentlyAvailable();

        // Assert
        result.ShouldBeTrue();
    }
}
