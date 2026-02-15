using CycleStore.Domain.Constants;
using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;
using CycleStore.Domain.Events;
using CycleStore.Domain.Tests.Builders;
using FluentAssertions;
using Shouldly;

namespace CycleStore.Domain.Tests.Entities;

public class ProductTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidParameters_ShouldSucceed()
    {
        // Arrange & Act
        var product = ProductBuilder.Default().Build();

        // Assert
        product.Should().NotBeNull();
        product.Name.Should().Be("Test Product");
        product.ProductNumber.Value.Should().Be("TP-001");
        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_WithValidParameters_ShouldRaiseProductCreatedEvent()
    {
        // Arrange & Act
        var product = ProductBuilder.Default().Build();

        // Assert
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<ProductCreatedEvent>();
        var createdEvent = product.DomainEvents.First() as ProductCreatedEvent;
        createdEvent!.ProductId.Should().Be(product.Id);
        createdEvent.ProductName.Should().Be(product.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ShouldThrowArgumentException(string? name)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductBuilder.Default().WithName(name!).Build());
        exception.Message.Should().Contain("Product name cannot be empty");
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ShouldThrowArgumentException()
    {
        // Arrange
        var longName = new string('A', ValidationConstants.Product.MaxNameLength + 1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductBuilder.Default().WithName(longName).Build());
        exception.Message.Should().Contain("cannot exceed");
    }

    [Fact]
    public void Create_WithFinishedGoodsAndNoProductModel_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductBuilder.Default()
                .WithFinishedGoodsFlag(true)
                .WithProductModelId(null)
                .Build());
        exception.Message.Should().Contain("Finished goods products must have a product model");
    }

    [Fact]
    public void Create_WithNonFinishedGoodsAndNoProductModel_ShouldSucceed()
    {
        // Act
        var product = ProductBuilder.Default()
            .WithFinishedGoodsFlag(false)
            .WithProductModelId(null)
            .Build();

        // Assert
        product.Should().NotBeNull();
        product.ProductModelId.Should().BeNull();
    }

    [Fact]
    public void Create_WithInvalidInventoryLevels_ShouldThrowArgumentException()
    {
        // Act & Assert - Reorder point less than safety stock
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductBuilder.Default().WithInventoryLevels(100, 50).Build());
        exception.Message.Should().Contain("Reorder point should be at least equal to safety stock");
    }

    [Fact]
    public void Create_WithInsufficientPriceMarkup_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductBuilder.Default().WithPricing(100.00m, 100.00m).Build());
        exception.Message.Should().Contain("markup");
    }

    #endregion

    #region Update Tests

    [Fact]
    public void UpdateName_WithValidName_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        var newName = "Updated Product Name";

        // Act
        product.UpdateName(newName);

        // Assert
        product.Name.Should().Be(newName);
    }

    [Fact]
    public void UpdatePrice_WithValidPrices_ShouldUpdateAndRaiseEvent()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        product.ClearDomainEvents(); // Clear creation event
        var newStandardCost = 120.00m;
        var newListPrice = 180.00m;

        // Act
        product.UpdatePrice(newStandardCost, newListPrice);

        // Assert
        product.Price.StandardCost.Should().Be(newStandardCost);
        product.Price.ListPrice.Should().Be(newListPrice);
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<ProductPriceChangedEvent>();
    }

    [Fact]
    public void UpdatePrice_WithSamePrices_ShouldNotRaiseEvent()
    {
        // Arrange
        var product = ProductBuilder.Default().WithPricing(100.00m, 150.00m).Build();
        product.ClearDomainEvents();

        // Act
        product.UpdatePrice(100.00m, 150.00m);

        // Assert
        product.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void UpdateInventoryLevels_WithValidLevels_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        short newSafetyStock = 200;
        short newReorderPoint = 300;

        // Act
        product.UpdateInventoryLevels(newSafetyStock, newReorderPoint);

        // Assert
        product.SafetyStockLevel.Should().Be(newSafetyStock);
        product.ReorderPoint.Should().Be(newReorderPoint);
    }

    [Fact]
    public void UpdateColor_WithValidColor_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        var newColor = "Blue";

        // Act
        product.UpdateColor(newColor);

        // Assert
        product.Color.Should().Be(newColor);
    }

    [Fact]
    public void UpdateDimensions_WithValidDimensions_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();

        // Act
        product.UpdateDimensions("Large", "CM", 15.5m, "LB");

        // Assert
        product.Dimensions.Size.Should().Be("Large");
        product.Dimensions.Weight.Should().Be(15.5m);
    }

    #endregion

    #region Discontinue Tests

    [Fact]
    public void Discontinue_WhenNotDiscontinued_ShouldDiscontinueAndRaiseEvent()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        product.ClearDomainEvents();

        // Act
        product.Discontinue();

        // Assert
        product.IsDiscontinued.Should().BeTrue();
        product.DiscontinuedDate.Should().NotBeNull();
        product.IsActive.Should().BeFalse();
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<ProductDiscontinuedEvent>();
    }

    [Fact]
    public void Discontinue_WhenAlreadyDiscontinued_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        product.Discontinue();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => product.Discontinue());
        exception.Message.Should().Contain("already discontinued");
    }

    [Fact]
    public void UpdateSellDates_WhenDiscontinued_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        product.Discontinue();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            product.UpdateSellDates(DateTime.UtcNow, DateTime.UtcNow.AddDays(30)));
        exception.Message.Should().Contain("Cannot change sell dates for discontinued products");
    }

    #endregion

    #region Business Logic Tests

    [Fact]
    public void IsActive_WithCurrentDateInSellPeriod_ShouldReturnTrue()
    {
        // Arrange
        var product = ProductBuilder.Default()
            .WithSellDates(DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(10))
            .Build();

        // Act & Assert
        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void IsActive_WithFutureSellStartDate_ShouldReturnFalse()
    {
        // Arrange
        var product = ProductBuilder.Default()
            .WithSellDates(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20))
            .Build();

        // Act & Assert
        product.IsActive.Should().BeFalse();
    }

    [Fact]
    public void IsActive_WithPastSellEndDate_ShouldReturnFalse()
    {
        // Arrange
        var product = ProductBuilder.Default()
            .WithSellDates(DateTime.UtcNow.AddDays(-20), DateTime.UtcNow.AddDays(-10))
            .Build();

        // Act & Assert
        product.IsActive.Should().BeFalse();
    }

    [Fact]
    public void AssignToSubcategory_WithValidSubcategoryId_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        var newSubcategoryId = 5;

        // Act
        product.AssignToSubcategory(newSubcategoryId);

        // Assert
        product.ProductSubcategoryId.Should().Be(newSubcategoryId);
    }

    [Fact]
    public void AssignToSubcategory_WithZeroOrNegativeId_ShouldThrowArgumentException()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            product.AssignToSubcategory(0));
        exception.Message.Should().Contain("Subcategory ID must be positive");
    }

    [Fact]
    public void AssignProductModel_WithValidModelId_ShouldUpdateSuccessfully()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        var newModelId = 5;

        // Act
        product.AssignProductModel(newModelId);

        // Assert
        product.ProductModelId.Should().Be(newModelId);
    }

    [Fact]
    public void AssignProductModel_ForFinishedGoodsWithNull_ShouldThrowArgumentException()
    {
        // Arrange
        var product = ProductBuilder.Default()
            .WithFinishedGoodsFlag(true)
            .WithProductModelId(1)
            .Build();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            product.AssignProductModel(null));
        exception.Message.Should().Contain("Finished goods products must have a product model");
    }

    #endregion

    #region Domain Events Tests

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();
        product.DomainEvents.Should().HaveCount(1); // Creation event

        // Act
        product.ClearDomainEvents();

        // Assert
        product.DomainEvents.Should().BeEmpty();
    }

    #endregion

    #region ToString Tests

    [Fact]
    public void ToString_ShouldIncludeNameAndStatus()
    {
        // Arrange
        var product = ProductBuilder.Default().Build();

        // Act
        var result = product.ToString();

        // Assert
        result.Should().Contain(product.Name);
        result.Should().Contain(product.ProductNumber.Value);
        result.Should().Contain(product.IsActive ? "Active" : "Inactive");
    }

    #endregion
}
