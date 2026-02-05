using AdventureWorks.Domain.Entities;
using Shouldly;
using Xunit;

namespace AdventureWorks.Domain.UnitTests.Entities;

public class ProductTests
{
    [Fact]
    public void IsDiscontinued_WhenDiscontinuedDateIsSet_ReturnsTrue()
    {
        // Arrange
        var product = new Product
        {
            DiscontinuedDate = DateTime.UtcNow
        };

        // Act
        var result = product.IsDiscontinued();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsDiscontinued_WhenDiscontinuedDateIsNull_ReturnsFalse()
    {
        // Arrange
        var product = new Product
        {
            DiscontinuedDate = null
        };

        // Act
        var result = product.IsDiscontinued();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void UpdatePrice_WithValidPrices_UpdatesSuccessfully()
    {
        // Arrange
        var product = new Product
        {
            ListPrice = 100,
            StandardCost = 50
        };

        // Act
        product.UpdatePrice(150, 75);

        // Assert
        product.ListPrice.ShouldBe(150);
        product.StandardCost.ShouldBe(75);
    }

    [Fact]
    public void UpdatePrice_WithNegativeListPrice_ThrowsArgumentException()
    {
        // Arrange
        var product = new Product();

        // Act & Assert
        Should.Throw<ArgumentException>(() => product.UpdatePrice(-10, 50));
    }
}
