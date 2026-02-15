using CycleStore.Domain.Constants;
using CycleStore.Domain.ValueObjects;
using FluentAssertions;

namespace CycleStore.Domain.Tests.ValueObjects;

public class ProductIdentifierTests
{
    [Theory]
    [InlineData("BK-R19B-58")]
    [InlineData("CA-5965")]
    [InlineData("TP-001")]
    [InlineData("ABC123")]
    public void Create_WithValidProductNumber_ShouldSucceed(string productNumber)
    {
        // Act
        var identifier = ProductIdentifier.Create(productNumber);

        // Assert
        identifier.Value.Should().Be(productNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyProductNumber_ShouldThrowArgumentException(string? productNumber)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductIdentifier.Create(productNumber!));
        exception.Message.Should().Contain("Product number cannot be empty");
    }

    [Fact]
    public void Create_WithExcessiveLength_ShouldThrowArgumentException()
    {
        // Arrange
        var longProductNumber = new string('A', ValidationConstants.Product.MaxProductNumberLength + 1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductIdentifier.Create(longProductNumber));
        exception.Message.Should().Contain("cannot exceed");
    }

    [Theory]
    [InlineData("BK@R19B")]
    [InlineData("CA.5965")]
    [InlineData("TP_001")]
    [InlineData("ABC#123")]
    public void Create_WithInvalidCharacters_ShouldThrowArgumentException(string productNumber)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ProductIdentifier.Create(productNumber));
        exception.Message.Should().Contain("must contain only letters, numbers, and hyphens");
    }

    [Fact]
    public void Create_WithWhitespace_ShouldTrimAndSucceed()
    {
        // Arrange
        var productNumber = "  BK-R19B-58  ";

        // Act
        var identifier = ProductIdentifier.Create(productNumber);

        // Assert
        identifier.Value.Should().Be("BK-R19B-58");
    }

    [Theory]
    [InlineData("BK-R19B-58", true)]
    [InlineData("CA-5965", true)]
    [InlineData("ABC123", false)]
    public void HasStandardFormat_ShouldIdentifyFormatCorrectly(string productNumber, bool expectedHasStandardFormat)
    {
        // Arrange
        var identifier = ProductIdentifier.Create(productNumber);

        // Act
        var hasStandardFormat = identifier.HasStandardFormat();

        // Assert
        hasStandardFormat.Should().Be(expectedHasStandardFormat);
    }

    [Theory]
    [InlineData("BK-R19B-58", "BK")]
    [InlineData("CA-5965", "CA")]
    [InlineData("ABC-123-XYZ", "ABC")]
    [InlineData("ABC123", null)]
    public void GetPrefix_ShouldExtractPrefixCorrectly(string productNumber, string? expectedPrefix)
    {
        // Arrange
        var identifier = ProductIdentifier.Create(productNumber);

        // Act
        var prefix = identifier.GetPrefix();

        // Assert
        prefix.Should().Be(expectedPrefix);
    }

    [Fact]
    public void Equals_WithSameProductNumber_ShouldReturnTrue()
    {
        // Arrange
        var identifier1 = ProductIdentifier.Create("BK-R19B-58");
        var identifier2 = ProductIdentifier.Create("BK-R19B-58");

        // Act & Assert
        identifier1.Equals(identifier2).Should().BeTrue();
        (identifier1 == identifier2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentCase_ShouldReturnTrue()
    {
        // Arrange - Product numbers are case-insensitive
        var identifier1 = ProductIdentifier.Create("BK-R19B-58");
        var identifier2 = ProductIdentifier.Create("bk-r19b-58");

        // Act & Assert
        identifier1.Equals(identifier2).Should().BeTrue();
        (identifier1 == identifier2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentProductNumber_ShouldReturnFalse()
    {
        // Arrange
        var identifier1 = ProductIdentifier.Create("BK-R19B-58");
        var identifier2 = ProductIdentifier.Create("CA-5965");

        // Act & Assert
        identifier1.Equals(identifier2).Should().BeFalse();
        (identifier1 != identifier2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameProductNumber_ShouldReturnSameHashCode()
    {
        // Arrange
        var identifier1 = ProductIdentifier.Create("BK-R19B-58");
        var identifier2 = ProductIdentifier.Create("BK-R19B-58");

        // Act & Assert
        identifier1.GetHashCode().Should().Be(identifier2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_WithDifferentCase_ShouldReturnSameHashCode()
    {
        // Arrange - Case-insensitive comparison
        var identifier1 = ProductIdentifier.Create("BK-R19B-58");
        var identifier2 = ProductIdentifier.Create("bk-r19b-58");

        // Act & Assert
        identifier1.GetHashCode().Should().Be(identifier2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var productNumber = "BK-R19B-58";
        var identifier = ProductIdentifier.Create(productNumber);

        // Act
        var result = identifier.ToString();

        // Assert
        result.Should().Be(productNumber);
    }

    [Fact]
    public void ImplicitConversion_ToString_ShouldWork()
    {
        // Arrange
        var identifier = ProductIdentifier.Create("BK-R19B-58");

        // Act
        string value = identifier;

        // Assert
        value.Should().Be("BK-R19B-58");
    }
}
