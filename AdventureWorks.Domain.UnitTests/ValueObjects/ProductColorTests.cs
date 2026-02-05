using AdventureWorks.Domain.ValueObjects;
using FluentAssertions;

namespace AdventureWorks.Domain.UnitTests.ValueObjects;

public class ProductColorTests
{
    [Fact]
    public void ProductColor_WithSameValue_ShouldBeEqual()
    {
        // Arrange
        var color1 = ProductColor.From("Red");
        var color2 = ProductColor.From("Red");

        // Act & Assert
        color1.Should().Be(color2);
        (color1 == color2).Should().BeTrue();
    }

    [Fact]
    public void ProductColor_WithDifferentValue_ShouldNotBeEqual()
    {
        // Arrange
        var color1 = ProductColor.From("Red");
        var color2 = ProductColor.From("Blue");

        // Act & Assert
        color1.Should().NotBe(color2);
        (color1 != color2).Should().BeTrue();
    }

    [Fact]
    public void ProductColor_ToString_ShouldReturnValue()
    {
        // Arrange
        var color = ProductColor.From("Green");

        // Act
        var result = color.ToString();

        // Assert
        result.Should().Be("Green");
    }

    [Fact]
    public void ProductColor_ImplicitConversion_ShouldWork()
    {
        // Arrange
        var color = ProductColor.From("Yellow");

        // Act
        string colorString = color;

        // Assert
        colorString.Should().Be("Yellow");
    }
}
