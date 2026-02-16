using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Domain.UnitTests.Entities;

[TestFixture]
public class ProductTests
{
    [Test]
    public void Constructor_ValidValues_CreatesProduct()
    {
        // Arrange
        var name = "Test Product";
        var productNumber = "TP-001";
        var safetyStockLevel = (short)100;
        var reorderPoint = (short)50;
        var standardCost = 10.50m;
        var listPrice = 15.99m;
        var daysToManufacture = 5;
        var sellStartDate = DateTime.UtcNow;

        // Act
        var product = new Product(
            name,
            productNumber,
            true,
            true,
            safetyStockLevel,
            reorderPoint,
            standardCost,
            listPrice,
            daysToManufacture,
            sellStartDate
        );

        // Assert
        Assert.That(product, Is.Not.Null);
        Assert.That(product.Name, Is.EqualTo(name));
        Assert.That(product.ProductNumber, Is.EqualTo(productNumber));
        Assert.That(product.SafetyStockLevel, Is.EqualTo(safetyStockLevel));
        Assert.That(product.ReorderPoint, Is.EqualTo(reorderPoint));
        Assert.That(product.StandardCost, Is.EqualTo(standardCost));
        Assert.That(product.ListPrice, Is.EqualTo(listPrice));
        Assert.That(product.DaysToManufacture, Is.EqualTo(daysToManufacture));
        Assert.That(product.SellStartDate, Is.EqualTo(sellStartDate));
    }

    [Test]
    public void Constructor_NullName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(
            null!,
            "TP-001",
            true,
            true,
            100,
            50,
            10.50m,
            15.99m,
            5,
            DateTime.UtcNow
        ));
    }

    [Test]
    public void Constructor_EmptyName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(
            "",
            "TP-001",
            true,
            true,
            100,
            50,
            10.50m,
            15.99m,
            5,
            DateTime.UtcNow
        ));
    }

    [Test]
    public void Constructor_NegativeStandardCost_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(
            "Test Product",
            "TP-001",
            true,
            true,
            100,
            50,
            -10.50m,
            15.99m,
            5,
            DateTime.UtcNow
        ));
    }

    [Test]
    public void Constructor_NegativeListPrice_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(
            "Test Product",
            "TP-001",
            true,
            true,
            100,
            50,
            10.50m,
            -15.99m,
            5,
            DateTime.UtcNow
        ));
    }

    [Test]
    public void SetColor_ValidColor_UpdatesColor()
    {
        // Arrange
        var product = CreateValidProduct();
        var color = "Red";

        // Act
        product.SetColor(color);

        // Assert
        Assert.That(product.Color, Is.EqualTo(color));
    }

    [Test]
    public void SetSize_ValidSize_UpdatesSize()
    {
        // Arrange
        var product = CreateValidProduct();
        var size = "M";
        var unitMeasure = "CM";

        // Act
        product.SetSize(size, unitMeasure);

        // Assert
        Assert.That(product.Size, Is.EqualTo(size));
        Assert.That(product.SizeUnitMeasureCode, Is.EqualTo(unitMeasure));
    }

    [Test]
    public void SetWeight_ValidWeight_UpdatesWeight()
    {
        // Arrange
        var product = CreateValidProduct();
        var weight = 1.5m;
        var unitMeasure = "LB";

        // Act
        product.SetWeight(weight, unitMeasure);

        // Assert
        Assert.That(product.Weight, Is.EqualTo(weight));
        Assert.That(product.WeightUnitMeasureCode, Is.EqualTo(unitMeasure));
    }

    [Test]
    public void SetWeight_NegativeWeight_ThrowsArgumentException()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => product.SetWeight(-1.5m, "LB"));
    }

    [Test]
    public void UpdateBasicInfo_ValidValues_UpdatesProduct()
    {
        // Arrange
        var product = CreateValidProduct();
        var newName = "Updated Product";
        var newProductNumber = "UP-002";

        // Act
        product.UpdateBasicInfo(newName, newProductNumber);

        // Assert
        Assert.That(product.Name, Is.EqualTo(newName));
        Assert.That(product.ProductNumber, Is.EqualTo(newProductNumber));
    }

    [Test]
    public void UpdatePricing_ValidValues_UpdatesPrices()
    {
        // Arrange
        var product = CreateValidProduct();
        var newStandardCost = 20.00m;
        var newListPrice = 30.00m;

        // Act
        product.UpdatePricing(newStandardCost, newListPrice);

        // Assert
        Assert.That(product.StandardCost, Is.EqualTo(newStandardCost));
        Assert.That(product.ListPrice, Is.EqualTo(newListPrice));
    }

    [Test]
    public void UpdateInventoryLevels_ValidValues_UpdatesLevels()
    {
        // Arrange
        var product = CreateValidProduct();
        var newSafetyStockLevel = (short)200;
        var newReorderPoint = (short)100;

        // Act
        product.UpdateInventoryLevels(newSafetyStockLevel, newReorderPoint);

        // Assert
        Assert.That(product.SafetyStockLevel, Is.EqualTo(newSafetyStockLevel));
        Assert.That(product.ReorderPoint, Is.EqualTo(newReorderPoint));
    }

    private static Product CreateValidProduct()
    {
        return new Product(
            "Test Product",
            "TP-001",
            true,
            true,
            100,
            50,
            10.50m,
            15.99m,
            5,
            DateTime.UtcNow
        );
    }
}
