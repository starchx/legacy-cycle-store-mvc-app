using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Domain.UnitTests.Entities;

[TestFixture]
public class ProductCategoryTests
{
    [Test]
    public void Constructor_ValidName_CreatesCategory()
    {
        // Arrange
        var name = "Test Category";

        // Act
        var category = new ProductCategory(name);

        // Assert
        Assert.That(category, Is.Not.Null);
        Assert.That(category.Name, Is.EqualTo(name));
    }

    [Test]
    public void Constructor_NullName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new ProductCategory(null!));
    }

    [Test]
    public void Constructor_EmptyName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new ProductCategory(""));
    }

    [Test]
    public void Constructor_WhitespaceName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new ProductCategory("   "));
    }

    [Test]
    public void UpdateName_ValidName_UpdatesName()
    {
        // Arrange
        var category = new ProductCategory("Original Name");
        var newName = "Updated Name";

        // Act
        category.UpdateName(newName);

        // Assert
        Assert.That(category.Name, Is.EqualTo(newName));
    }

    [Test]
    public void UpdateName_NullName_ThrowsArgumentException()
    {
        // Arrange
        var category = new ProductCategory("Original Name");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => category.UpdateName(null!));
    }

    [Test]
    public void UpdateName_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        var category = new ProductCategory("Original Name");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => category.UpdateName(""));
    }
}
