using CycleStore.Domain.Constants;
using CycleStore.Domain.Enums;
using CycleStore.Domain.Events;
using CycleStore.Domain.ValueObjects;

namespace CycleStore.Domain.Entities;

/// <summary>
/// Represents a product in the domain model. This is an aggregate root.
/// Products are the core entity representing items available for sale.
/// Business Rules:
/// - Product name and number must be unique
/// - List price must be greater than standard cost plus minimum markup
/// - Sell start date must be before sell end date
/// - Discontinued products cannot be reactivated
/// - Finished goods must have a product model
/// - Products with inventory cannot have negative stock (based on business rules)
/// </summary>
public sealed class Product : BaseEntity<int>
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Gets the product name (unique, required).
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the product identifier/number (unique, required).
    /// </summary>
    public ProductIdentifier ProductNumber { get; private set; }

    /// <summary>
    /// Gets whether this product is manufactured in-house.
    /// </summary>
    public bool MakeFlag { get; private set; }

    /// <summary>
    /// Gets whether this is a finished goods product (ready for sale).
    /// </summary>
    public bool FinishedGoodsFlag { get; private set; }

    /// <summary>
    /// Gets the product color (optional).
    /// </summary>
    public string? Color { get; private set; }

    /// <summary>
    /// Gets the safety stock level (minimum inventory quantity).
    /// </summary>
    public short SafetyStockLevel { get; private set; }

    /// <summary>
    /// Gets the reorder point (inventory level triggering reorder).
    /// </summary>
    public short ReorderPoint { get; private set; }

    /// <summary>
    /// Gets the pricing information (standard cost and list price).
    /// </summary>
    public Price Price { get; private set; }

    /// <summary>
    /// Gets the product dimensions (size, weight, and measurement units).
    /// </summary>
    public ProductDimensions Dimensions { get; private set; }

    /// <summary>
    /// Gets the number of days required to manufacture this product.
    /// </summary>
    public int DaysToManufacture { get; private set; }

    /// <summary>
    /// Gets the product line classification.
    /// </summary>
    public ProductLine? ProductLine { get; private set; }

    /// <summary>
    /// Gets the product class (quality/market segment).
    /// </summary>
    public ProductClass? Class { get; private set; }

    /// <summary>
    /// Gets the product style (gender/target market).
    /// </summary>
    public ProductStyle? Style { get; private set; }

    /// <summary>
    /// Gets the subcategory ID this product belongs to (optional).
    /// </summary>
    public int? ProductSubcategoryId { get; private set; }

    /// <summary>
    /// Gets the product model ID (required for finished goods).
    /// </summary>
    public int? ProductModelId { get; private set; }

    /// <summary>
    /// Gets the date when this product becomes available for sale.
    /// </summary>
    public DateTime SellStartDate { get; private set; }

    /// <summary>
    /// Gets the date when this product is no longer available for sale (optional).
    /// </summary>
    public DateTime? SellEndDate { get; private set; }

    /// <summary>
    /// Gets the date when this product was discontinued (optional).
    /// </summary>
    public DateTime? DiscontinuedDate { get; private set; }

    /// <summary>
    /// Gets whether this product is currently active and available for sale.
    /// </summary>
    public bool IsActive => !DiscontinuedDate.HasValue &&
                            DateTime.UtcNow >= SellStartDate &&
                            (!SellEndDate.HasValue || DateTime.UtcNow <= SellEndDate.Value);

    /// <summary>
    /// Gets whether this product is discontinued.
    /// </summary>
    public bool IsDiscontinued => DiscontinuedDate.HasValue;

    /// <summary>
    /// Gets the collection of domain events raised by this aggregate.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Private parameterless constructor for EF Core and serialization.
    /// </summary>
    private Product()
    {
        Name = string.Empty;
        ProductNumber = null!;
        Price = null!;
        Dimensions = null!;
    }

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private Product(
        int id,
        string name,
        ProductIdentifier productNumber,
        bool makeFlag,
        bool finishedGoodsFlag,
        string? color,
        short safetyStockLevel,
        short reorderPoint,
        Price price,
        ProductDimensions dimensions,
        int daysToManufacture,
        ProductLine? productLine,
        ProductClass? productClass,
        ProductStyle? style,
        int? productSubcategoryId,
        int? productModelId,
        DateTime sellStartDate,
        DateTime? sellEndDate) : this()
    {
        Id = id;
        Name = name;
        ProductNumber = productNumber;
        MakeFlag = makeFlag;
        FinishedGoodsFlag = finishedGoodsFlag;
        Color = color;
        SafetyStockLevel = safetyStockLevel;
        ReorderPoint = reorderPoint;
        Price = price;
        Dimensions = dimensions;
        DaysToManufacture = daysToManufacture;
        ProductLine = productLine;
        Class = productClass;
        Style = style;
        ProductSubcategoryId = productSubcategoryId;
        ProductModelId = productModelId;
        SellStartDate = sellStartDate;
        SellEndDate = sellEndDate;
    }

    /// <summary>
    /// Creates a new Product with validation and business rules enforcement.
    /// </summary>
    public static Product Create(
        int id,
        string name,
        string productNumber,
        bool makeFlag,
        bool finishedGoodsFlag,
        string? color,
        short safetyStockLevel,
        short reorderPoint,
        decimal standardCost,
        decimal listPrice,
        string? size = null,
        string? sizeUnitMeasureCode = null,
        decimal? weight = null,
        string? weightUnitMeasureCode = null,
        int daysToManufacture = BusinessRuleConstants.Product.DefaultDaysToManufacture,
        ProductLine? productLine = null,
        ProductClass? productClass = null,
        ProductStyle? style = null,
        int? productSubcategoryId = null,
        int? productModelId = null,
        DateTime? sellStartDate = null,
        DateTime? sellEndDate = null)
    {
        // Validate and create value objects
        ValidateName(name);
        var productIdentifier = ProductIdentifier.Create(productNumber);
        var price = Price.Create(standardCost, listPrice);
        var dimensions = ProductDimensions.Create(size, sizeUnitMeasureCode, weight, weightUnitMeasureCode);

        // Validate inventory levels
        ValidateInventoryLevels(safetyStockLevel, reorderPoint);

        // Validate color
        ValidateColor(color);

        // Validate days to manufacture
        ValidateDaysToManufacture(daysToManufacture);

        // Validate sell dates
        var actualSellStartDate = sellStartDate ?? DateTime.UtcNow;
        ValidateSellDates(actualSellStartDate, sellEndDate);

        // Business rule: Finished goods must have a product model
        if (finishedGoodsFlag && BusinessRuleConstants.Product.FinishedGoodsRequireModel && !productModelId.HasValue)
        {
            throw new ArgumentException("Finished goods products must have a product model assigned.", nameof(productModelId));
        }

        var product = new Product(
            id,
            name.Trim(),
            productIdentifier,
            makeFlag,
            finishedGoodsFlag,
            string.IsNullOrWhiteSpace(color) ? null : color.Trim(),
            safetyStockLevel,
            reorderPoint,
            price,
            dimensions,
            daysToManufacture,
            productLine,
            productClass,
            style,
            productSubcategoryId,
            productModelId,
            actualSellStartDate,
            sellEndDate);

        // Raise domain event
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name, product.ProductNumber.Value));

        return product;
    }

    /// <summary>
    /// Updates the product name with validation.
    /// </summary>
    public void UpdateName(string newName)
    {
        ValidateName(newName);

        if (Name != newName.Trim())
        {
            Name = newName.Trim();
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Updates the product pricing with validation and raises a domain event.
    /// </summary>
    public void UpdatePrice(decimal newStandardCost, decimal newListPrice)
    {
        var oldPrice = Price;
        var newPrice = Price.Create(newStandardCost, newListPrice);

        if (newPrice != oldPrice)
        {
            Price = newPrice;
            UpdateModifiedDate();

            // Raise domain event for price change
            AddDomainEvent(new ProductPriceChangedEvent(
                Id,
                Name,
                oldPrice.StandardCost,
                oldPrice.ListPrice,
                newPrice.StandardCost,
                newPrice.ListPrice));
        }
    }

    /// <summary>
    /// Updates the product dimensions.
    /// </summary>
    public void UpdateDimensions(string? size, string? sizeUnitMeasureCode, decimal? weight, string? weightUnitMeasureCode)
    {
        var newDimensions = ProductDimensions.Create(size, sizeUnitMeasureCode, weight, weightUnitMeasureCode);

        if (newDimensions != Dimensions)
        {
            Dimensions = newDimensions;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Updates inventory levels with validation.
    /// </summary>
    public void UpdateInventoryLevels(short newSafetyStockLevel, short newReorderPoint)
    {
        ValidateInventoryLevels(newSafetyStockLevel, newReorderPoint);

        if (SafetyStockLevel != newSafetyStockLevel || ReorderPoint != newReorderPoint)
        {
            SafetyStockLevel = newSafetyStockLevel;
            ReorderPoint = newReorderPoint;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Updates the product color.
    /// </summary>
    public void UpdateColor(string? newColor)
    {
        ValidateColor(newColor);

        var trimmedColor = string.IsNullOrWhiteSpace(newColor) ? null : newColor.Trim();

        if (Color != trimmedColor)
        {
            Color = trimmedColor;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Assigns the product to a subcategory.
    /// </summary>
    public void AssignToSubcategory(int? subcategoryId)
    {
        if (subcategoryId.HasValue && subcategoryId.Value <= 0)
        {
            throw new ArgumentException("Subcategory ID must be positive.", nameof(subcategoryId));
        }

        if (ProductSubcategoryId != subcategoryId)
        {
            ProductSubcategoryId = subcategoryId;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Assigns a product model.
    /// </summary>
    public void AssignProductModel(int? modelId)
    {
        if (modelId.HasValue && modelId.Value <= 0)
        {
            throw new ArgumentException("Product model ID must be positive.", nameof(modelId));
        }

        // Business rule: Finished goods must have a product model
        if (FinishedGoodsFlag && BusinessRuleConstants.Product.FinishedGoodsRequireModel && !modelId.HasValue)
        {
            throw new ArgumentException("Finished goods products must have a product model assigned.");
        }

        if (ProductModelId != modelId)
        {
            ProductModelId = modelId;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Discontinues this product, preventing further sales.
    /// </summary>
    public void Discontinue()
    {
        if (IsDiscontinued)
        {
            throw new InvalidOperationException($"Product '{Name}' is already discontinued.");
        }

        DiscontinuedDate = DateTime.UtcNow;

        // If no sell end date is set, set it to now
        if (!SellEndDate.HasValue || SellEndDate.Value > DiscontinuedDate.Value)
        {
            SellEndDate = DiscontinuedDate.Value;
        }

        UpdateModifiedDate();

        // Raise domain event
        AddDomainEvent(new ProductDiscontinuedEvent(Id, Name, DiscontinuedDate.Value));
    }

    /// <summary>
    /// Updates the sell date range with validation.
    /// </summary>
    public void UpdateSellDates(DateTime newSellStartDate, DateTime? newSellEndDate)
    {
        ValidateSellDates(newSellStartDate, newSellEndDate);

        // Cannot change dates for discontinued products
        if (IsDiscontinued)
        {
            throw new InvalidOperationException("Cannot change sell dates for discontinued products.");
        }

        if (SellStartDate != newSellStartDate || SellEndDate != newSellEndDate)
        {
            SellStartDate = newSellStartDate;
            SellEndDate = newSellEndDate;
            UpdateModifiedDate();
        }
    }

    #region Validation Methods

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        }

        name = name.Trim();

        if (name.Length > ValidationConstants.Product.MaxNameLength)
        {
            throw new ArgumentException(
                $"Product name cannot exceed {ValidationConstants.Product.MaxNameLength} characters.",
                nameof(name));
        }
    }

    private static void ValidateInventoryLevels(short safetyStockLevel, short reorderPoint)
    {
        if (safetyStockLevel < ValidationConstants.Product.MinSafetyStockLevel)
        {
            throw new ArgumentException(
                $"Safety stock level must be at least {ValidationConstants.Product.MinSafetyStockLevel}.",
                nameof(safetyStockLevel));
        }

        if (safetyStockLevel > ValidationConstants.Product.MaxSafetyStockLevel)
        {
            throw new ArgumentException(
                $"Safety stock level cannot exceed {ValidationConstants.Product.MaxSafetyStockLevel}.",
                nameof(safetyStockLevel));
        }

        if (reorderPoint < ValidationConstants.Product.MinReorderPoint)
        {
            throw new ArgumentException(
                $"Reorder point must be at least {ValidationConstants.Product.MinReorderPoint}.",
                nameof(reorderPoint));
        }

        if (reorderPoint > ValidationConstants.Product.MaxReorderPoint)
        {
            throw new ArgumentException(
                $"Reorder point cannot exceed {ValidationConstants.Product.MaxReorderPoint}.",
                nameof(reorderPoint));
        }

        // Business rule: Reorder point should typically be higher than safety stock
        var recommendedReorderPoint = (short)(safetyStockLevel * BusinessRuleConstants.Product.ReorderPointMultiplier);
        if (reorderPoint < safetyStockLevel)
        {
            throw new ArgumentException(
                $"Reorder point should be at least equal to safety stock level. Recommended: {recommendedReorderPoint}.",
                nameof(reorderPoint));
        }
    }

    private static void ValidateColor(string? color)
    {
        if (!string.IsNullOrWhiteSpace(color) && color.Length > ValidationConstants.Product.MaxColorLength)
        {
            throw new ArgumentException(
                $"Color description cannot exceed {ValidationConstants.Product.MaxColorLength} characters.",
                nameof(color));
        }
    }

    private static void ValidateDaysToManufacture(int daysToManufacture)
    {
        if (daysToManufacture < ValidationConstants.Product.MinDaysToManufacture)
        {
            throw new ArgumentException(
                $"Days to manufacture must be at least {ValidationConstants.Product.MinDaysToManufacture}.",
                nameof(daysToManufacture));
        }

        if (daysToManufacture > ValidationConstants.Product.MaxDaysToManufacture)
        {
            throw new ArgumentException(
                $"Days to manufacture cannot exceed {ValidationConstants.Product.MaxDaysToManufacture}.",
                nameof(daysToManufacture));
        }
    }

    private static void ValidateSellDates(DateTime sellStartDate, DateTime? sellEndDate)
    {
        // Sell start date shouldn't be too far in the future
        var maxFutureSellStart = DateTime.UtcNow.AddDays(BusinessRuleConstants.Product.MaxDaysBeforeSellStart);
        if (sellStartDate > maxFutureSellStart)
        {
            throw new ArgumentException(
                $"Sell start date cannot be more than {BusinessRuleConstants.Product.MaxDaysBeforeSellStart} days in the future.",
                nameof(sellStartDate));
        }

        // Sell end date must be after sell start date
        if (sellEndDate.HasValue)
        {
            if (sellEndDate.Value <= sellStartDate)
            {
                throw new ArgumentException(
                    "Sell end date must be after sell start date.",
                    nameof(sellEndDate));
            }

            var sellPeriodDays = (sellEndDate.Value - sellStartDate).TotalDays;
            if (sellPeriodDays < BusinessRuleConstants.Product.MinimumSellPeriodDays)
            {
                throw new ArgumentException(
                    $"Sell period must be at least {BusinessRuleConstants.Product.MinimumSellPeriodDays} day(s).",
                    nameof(sellEndDate));
            }
        }
    }

    #endregion

    #region Domain Events

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all domain events. Should be called after events have been dispatched.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    #endregion

    public override string ToString()
    {
        return $"Product: {Name} ({ProductNumber}) - {(IsActive ? "Active" : "Inactive")}";
    }
}
