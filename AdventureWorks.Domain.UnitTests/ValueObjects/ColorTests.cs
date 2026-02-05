using AdventureWorks.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace AdventureWorks.Domain.UnitTests.ValueObjects;

public class ColorTests
{
    [Fact]
    public void ColorsWithSameValue_ShouldBeEqual()
    {
        // Arrange
        var color1 = new Color("Red");
        var color2 = new Color("Red");

        // Act & Assert
        color1.ShouldBe(color2);
        (color1 == color2).ShouldBeTrue();
    }

    [Fact]
    public void ColorsWithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var color1 = new Color("Red");
        var color2 = new Color("Blue");

        // Act & Assert
        color1.ShouldNotBe(color2);
        (color1 != color2).ShouldBeTrue();
    }

    [Fact]
    public void Color_ImplicitConversion_ToStringWorksCorrectly()
    {
        // Arrange
        var color = new Color("Green");

        // Act
        string value = color;

        // Assert
        value.ShouldBe("Green");
    }
}
