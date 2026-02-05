using AdventureWorks.Domain.Entities;
using AdventureWorks.Domain.Events;
using AdventureWorks.Domain.Exceptions;
using FluentAssertions;

namespace AdventureWorks.Domain.UnitTests.Entities;

public class ProductTests
{
    [Fact]
    public void UpdatePrice_WithValidPrices_ShouldUpdateValues()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TEST-001",
            StandardCost = 10.00m,
            ListPrice = 20.00m
        };

        // Act
        product.UpdatePrice(30.00m, 15.00m);

        // Assert
        product.ListPrice.Should().Be(30.00m);
        product.StandardCost.Should().Be(15.00m);
    }

    [Fact]
    public void UpdatePrice_WithZeroListPrice_ShouldThrowException()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            ProductNumber = "TEST-001"
        };

        // Act & Assert
        Assert.Throws<InvalidProductException>(() => product.UpdatePrice(0, 10));
    }

    [Fact]
    public void UpdatePrice_WithNegativeStandardCost_ShouldThrowException()
    {
        // Arrange
        var product = new Product();

        // Act & Assert
        Assert.Throws<InvalidProductException>(() => product.UpdatePrice(20, -5));
    }

    [Fact]
    public void UpdatePrice_ShouldRaiseDomainEvent()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test" };

        // Act
        product.UpdatePrice(100, 50);

        // Assert
        product.DomainEvents.Should().ContainSingle();
        product.DomainEvents.First().Should().BeOfType<ProductUpdatedEvent>();
    }

    [Fact]
    public void Discontinue_WhenNotDiscontinued_ShouldSetDates()
    {
        // Arrange
        var product = new Product();

        // Act
        product.Discontinue();

        // Assert
        product.DiscontinuedDate.Should().NotBeNull();
        product.SellEndDate.Should().NotBeNull();
    }

    [Fact]
    public void Discontinue_WhenAlreadyDiscontinued_ShouldThrowException()
    {
        // Arrange
        var product = new Product { DiscontinuedDate = DateTime.UtcNow };

        // Act & Assert
        Assert.Throws<InvalidProductException>(() => product.Discontinue());
    }

    [Fact]
    public void MarkAsCreated_ShouldRaiseDomainEvent()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "New Product" };

        // Act
        product.MarkAsCreated();

        // Assert
        product.DomainEvents.Should().ContainSingle();
        var evt = product.DomainEvents.First() as ProductCreatedEvent;
        evt.Should().NotBeNull();
        evt!.ProductId.Should().Be(1);
        evt.Name.Should().Be("New Product");
    }
}
