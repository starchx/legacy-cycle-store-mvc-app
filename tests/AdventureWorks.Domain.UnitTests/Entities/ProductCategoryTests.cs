using AdventureWorks.Domain.Entities;
using AdventureWorks.Domain.Events;
using FluentAssertions;

namespace AdventureWorks.Domain.UnitTests.Entities;

public class ProductCategoryTests
{
    [Fact]
    public void Create_ShouldCreateCategoryWithValidName()
    {
        // Arrange
        var name = "Test Category";

        // Act
        var category = ProductCategory.Create(name);

        // Assert
        category.Name.Should().Be(name);
        category.DomainEvents.Should().ContainSingle(e => e is ProductCategoryCreatedEvent);
    }

    [Fact]
    public void Create_ShouldThrowException_WhenNameIsEmpty()
    {
        // Act & Assert
        var act = () => ProductCategory.Create("");
        act.Should().Throw<ArgumentException>().WithMessage("*name*");
    }

    [Fact]
    public void UpdateName_ShouldUpdateCategoryName()
    {
        // Arrange
        var category = ProductCategory.Create("Old Name");
        var newName = "New Name";

        // Act
        category.UpdateName(newName);

        // Assert
        category.Name.Should().Be(newName);
    }
}
