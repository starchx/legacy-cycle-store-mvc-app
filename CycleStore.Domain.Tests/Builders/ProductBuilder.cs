using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;

namespace CycleStore.Domain.Tests.Builders;

/// <summary>
/// Test data builder for creating Product instances with default values.
/// Provides a fluent API for test data creation.
/// </summary>
public class ProductBuilder
{
    private int _id = 1;
    private string _name = "Test Product";
    private string _productNumber = "TP-001";
    private bool _makeFlag = true;
    private bool _finishedGoodsFlag = true;
    private string? _color = "Black";
    private short _safetyStockLevel = 100;
    private short _reorderPoint = 150;
    private decimal _standardCost = 100.00m;
    private decimal _listPrice = 150.00m;
    private string? _size = null;
    private string? _sizeUnitMeasureCode = null;
    private decimal? _weight = null;
    private string? _weightUnitMeasureCode = null;
    private int _daysToManufacture = 1;
    private ProductLine? _productLine = ProductLine.Road;
    private ProductClass? _productClass = ProductClass.High;
    private ProductStyle? _style = ProductStyle.Universal;
    private int? _productSubcategoryId = 1;
    private int? _productModelId = 1;
    private DateTime? _sellStartDate = null;
    private DateTime? _sellEndDate = null;

    public ProductBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public ProductBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductBuilder WithProductNumber(string productNumber)
    {
        _productNumber = productNumber;
        return this;
    }

    public ProductBuilder WithMakeFlag(bool makeFlag)
    {
        _makeFlag = makeFlag;
        return this;
    }

    public ProductBuilder WithFinishedGoodsFlag(bool finishedGoodsFlag)
    {
        _finishedGoodsFlag = finishedGoodsFlag;
        return this;
    }

    public ProductBuilder WithColor(string? color)
    {
        _color = color;
        return this;
    }

    public ProductBuilder WithInventoryLevels(short safetyStockLevel, short reorderPoint)
    {
        _safetyStockLevel = safetyStockLevel;
        _reorderPoint = reorderPoint;
        return this;
    }

    public ProductBuilder WithPricing(decimal standardCost, decimal listPrice)
    {
        _standardCost = standardCost;
        _listPrice = listPrice;
        return this;
    }

    public ProductBuilder WithDimensions(string? size, string? sizeUnit, decimal? weight, string? weightUnit)
    {
        _size = size;
        _sizeUnitMeasureCode = sizeUnit;
        _weight = weight;
        _weightUnitMeasureCode = weightUnit;
        return this;
    }

    public ProductBuilder WithDaysToManufacture(int days)
    {
        _daysToManufacture = days;
        return this;
    }

    public ProductBuilder WithProductLine(ProductLine? productLine)
    {
        _productLine = productLine;
        return this;
    }

    public ProductBuilder WithProductClass(ProductClass? productClass)
    {
        _productClass = productClass;
        return this;
    }

    public ProductBuilder WithStyle(ProductStyle? style)
    {
        _style = style;
        return this;
    }

    public ProductBuilder WithSubcategoryId(int? subcategoryId)
    {
        _productSubcategoryId = subcategoryId;
        return this;
    }

    public ProductBuilder WithProductModelId(int? modelId)
    {
        _productModelId = modelId;
        return this;
    }

    public ProductBuilder WithSellDates(DateTime? sellStartDate, DateTime? sellEndDate)
    {
        _sellStartDate = sellStartDate;
        _sellEndDate = sellEndDate;
        return this;
    }

    public Product Build()
    {
        return Product.Create(
            _id,
            _name,
            _productNumber,
            _makeFlag,
            _finishedGoodsFlag,
            _color,
            _safetyStockLevel,
            _reorderPoint,
            _standardCost,
            _listPrice,
            _size,
            _sizeUnitMeasureCode,
            _weight,
            _weightUnitMeasureCode,
            _daysToManufacture,
            _productLine,
            _productClass,
            _style,
            _productSubcategoryId,
            _productModelId,
            _sellStartDate,
            _sellEndDate);
    }

    /// <summary>
    /// Creates a default product builder with valid values.
    /// </summary>
    public static ProductBuilder Default() => new();

    /// <summary>
    /// Creates a bike product with typical bike characteristics.
    /// </summary>
    public static ProductBuilder Bike() => new ProductBuilder()
        .WithName("Mountain Bike Elite")
        .WithProductNumber("BK-M001")
        .WithColor("Red")
        .WithPricing(1200.00m, 1800.00m)
        .WithDimensions("Large", "CM", 15.5m, "LB")
        .WithProductLine(ProductLine.Mountain)
        .WithProductClass(ProductClass.High);

    /// <summary>
    /// Creates a component product (non-finished goods).
    /// </summary>
    public static ProductBuilder Component() => new ProductBuilder()
        .WithName("Brake Assembly")
        .WithProductNumber("CA-5965")
        .WithFinishedGoodsFlag(false)
        .WithProductModelId(null)
        .WithPricing(25.00m, 40.00m)
        .WithProductLine(null);
}
