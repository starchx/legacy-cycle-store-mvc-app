using CycleStore.Domain.Constants;
using CycleStore.Domain.ValueObjects;
using FluentAssertions;
using Shouldly;

namespace CycleStore.Domain.Tests.ValueObjects;

public class PriceTests
{
    [Fact]
    public void Create_WithValidPrices_ShouldSucceed()
    {
        // Arrange
        var standardCost = 100.00m;
        var listPrice = 150.00m;

        // Act
        var price = Price.Create(standardCost, listPrice);

        // Assert
        price.StandardCost.Should().Be(standardCost);
        price.ListPrice.Should().Be(listPrice);
    }

    [Fact]
    public void Create_WithStandardCostBelowMinimum_ShouldThrowArgumentException()
    {
        // Arrange
        var standardCost = -1.00m;
        var listPrice = 150.00m;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Price.Create(standardCost, listPrice));
        exception.Message.Should().Contain("Standard cost must be at least");
    }

    [Fact]
    public void Create_WithStandardCostAboveMaximum_ShouldThrowArgumentException()
    {
        // Arrange
        var standardCost = ValidationConstants.Product.MaxPrice + 1;
        var listPrice = ValidationConstants.Product.MaxPrice + 2;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Price.Create(standardCost, listPrice));
        exception.Message.Should().Contain("Standard cost cannot exceed");
    }

    [Fact]
    public void Create_WithListPriceBelowMinimum_ShouldThrowArgumentException()
    {
        // Arrange
        var standardCost = 100.00m;
        var listPrice = -1.00m;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Price.Create(standardCost, listPrice));
        exception.Message.Should().Contain("List price must be at least");
    }

    [Fact]
    public void Create_WithListPriceAboveMaximum_ShouldThrowArgumentException()
    {
        // Arrange
        var standardCost = 100.00m;
        var listPrice = ValidationConstants.Product.MaxPrice + 1;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Price.Create(standardCost, listPrice));
        exception.Message.Should().Contain("List price cannot exceed");
    }

    [Fact]
    public void Create_WithInsufficientMarkup_ShouldThrowArgumentException()
    {
        // Arrange
        var standardCost = 100.00m;
        var listPrice = 100.00m; // No markup

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Price.Create(standardCost, listPrice));
        exception.Message.Should().Contain("List price must be at least");
        exception.Message.Should().Contain("markup");
    }

    [Fact]
    public void Create_WithMinimumValidMarkup_ShouldSucceed()
    {
        // Arrange
        var standardCost = 100.00m;
        var listPrice = standardCost * (1 + BusinessRuleConstants.Product.MinimumMarkupPercentage);

        // Act
        var price = Price.Create(standardCost, listPrice);

        // Assert
        price.Should().NotBeNull();
        price.ListPrice.Should().Be(listPrice);
    }

    [Theory]
    [InlineData(100.00, 150.00, 50.00)]
    [InlineData(50.00, 100.00, 100.00)]
    [InlineData(200.00, 250.00, 25.00)]
    public void ProfitMarginPercentage_ShouldCalculateCorrectly(
        decimal standardCost, decimal listPrice, decimal expectedMargin)
    {
        // Arrange & Act
        var price = Price.Create(standardCost, listPrice);

        // Assert
        price.ProfitMarginPercentage.Should().BeApproximately(expectedMargin, 0.01m);
    }

    [Theory]
    [InlineData(100.00, 150.00, 50.00)]
    [InlineData(50.00, 100.00, 50.00)]
    [InlineData(200.00, 350.00, 150.00)]
    public void ProfitAmount_ShouldCalculateCorrectly(
        decimal standardCost, decimal listPrice, decimal expectedProfit)
    {
        // Arrange & Act
        var price = Price.Create(standardCost, listPrice);

        // Assert
        price.ProfitAmount.Should().Be(expectedProfit);
    }

    [Fact]
    public void WithListPrice_ShouldCreateNewPriceWithUpdatedListPrice()
    {
        // Arrange
        var originalPrice = Price.Create(100.00m, 150.00m);
        var newListPrice = 200.00m;

        // Act
        var updatedPrice = originalPrice.WithListPrice(newListPrice);

        // Assert
        updatedPrice.ListPrice.Should().Be(newListPrice);
        updatedPrice.StandardCost.Should().Be(originalPrice.StandardCost);
        updatedPrice.Should().NotBeSameAs(originalPrice); // Value objects are immutable
    }

    [Fact]
    public void WithStandardCost_ShouldCreateNewPriceWithUpdatedStandardCost()
    {
        // Arrange
        var originalPrice = Price.Create(100.00m, 150.00m);
        var newStandardCost = 80.00m;

        // Act
        var updatedPrice = originalPrice.WithStandardCost(newStandardCost);

        // Assert
        updatedPrice.StandardCost.Should().Be(newStandardCost);
        updatedPrice.ListPrice.Should().Be(originalPrice.ListPrice);
    }

    [Theory]
    [InlineData(0.0, 150.00)]
    [InlineData(0.10, 135.00)]
    [InlineData(0.25, 112.50)]
    [InlineData(0.50, 75.00)]
    public void CalculateDiscountedPrice_WithValidDiscount_ShouldCalculateCorrectly(
        decimal discountPercentage, decimal expectedDiscountedPrice)
    {
        // Arrange
        var price = Price.Create(100.00m, 150.00m);

        // Act
        var discountedPrice = price.CalculateDiscountedPrice(discountPercentage);

        // Assert
        discountedPrice.Should().BeApproximately(expectedDiscountedPrice, 0.01m);
    }

    [Fact]
    public void CalculateDiscountedPrice_WithNegativeDiscount_ShouldThrowArgumentException()
    {
        // Arrange
        var price = Price.Create(100.00m, 150.00m);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            price.CalculateDiscountedPrice(-0.10m));
        exception.Message.Should().Contain("Discount percentage must be between");
    }

    [Fact]
    public void CalculateDiscountedPrice_WithExcessiveDiscount_ShouldThrowArgumentException()
    {
        // Arrange
        var price = Price.Create(100.00m, 150.00m);
        var excessiveDiscount = BusinessRuleConstants.Product.MaximumDiscountPercentage + 0.01m;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            price.CalculateDiscountedPrice(excessiveDiscount));
        exception.Message.Should().Contain("Discount percentage must be between");
    }

    [Fact]
    public void Equals_WithSamePrices_ShouldReturnTrue()
    {
        // Arrange
        var price1 = Price.Create(100.00m, 150.00m);
        var price2 = Price.Create(100.00m, 150.00m);

        // Act & Assert
        price1.Equals(price2).Should().BeTrue();
        (price1 == price2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentPrices_ShouldReturnFalse()
    {
        // Arrange
        var price1 = Price.Create(100.00m, 150.00m);
        var price2 = Price.Create(100.00m, 160.00m);

        // Act & Assert
        price1.Equals(price2).Should().BeFalse();
        (price1 != price2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSamePrices_ShouldReturnSameHashCode()
    {
        // Arrange
        var price1 = Price.Create(100.00m, 150.00m);
        var price2 = Price.Create(100.00m, 150.00m);

        // Act & Assert
        price1.GetHashCode().Should().Be(price2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldFormatPriceInformation()
    {
        // Arrange
        var price = Price.Create(100.00m, 150.00m);

        // Act
        var result = price.ToString();

        // Assert
        result.Should().Contain("100");
        result.Should().Contain("150");
        result.Should().Contain("50"); // Margin percentage
    }
}
