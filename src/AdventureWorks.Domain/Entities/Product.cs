using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public string Name { get; private set; } = null!;
    
    public string ProductNumber { get; private set; } = null!;
    
    public bool MakeFlag { get; private set; }
    
    public bool FinishedGoodsFlag { get; private set; }
    
    public string? Color { get; private set; }
    
    public short SafetyStockLevel { get; private set; }
    
    public short ReorderPoint { get; private set; }
    
    public decimal StandardCost { get; private set; }
    
    public decimal ListPrice { get; private set; }
    
    public string? Size { get; private set; }
    
    public string? SizeUnitMeasureCode { get; private set; }
    
    public string? WeightUnitMeasureCode { get; private set; }
    
    public decimal? Weight { get; private set; }
    
    public int DaysToManufacture { get; private set; }
    
    public string? ProductLine { get; private set; }
    
    public string? Class { get; private set; }
    
    public string? Style { get; private set; }
    
    public int? ProductSubcategoryID { get; private set; }
    
    public int? ProductModelID { get; private set; }
    
    public DateTime SellStartDate { get; private set; }
    
    public DateTime? SellEndDate { get; private set; }
    
    public DateTime? DiscontinuedDate { get; private set; }

    public Product()
    {
    }

    public Product(
        string name,
        string productNumber,
        bool makeFlag,
        bool finishedGoodsFlag,
        short safetyStockLevel,
        short reorderPoint,
        decimal standardCost,
        decimal listPrice,
        int daysToManufacture,
        DateTime sellStartDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(productNumber))
        {
            throw new ArgumentException("ProductNumber cannot be null or empty", nameof(productNumber));
        }

        if (safetyStockLevel < 0)
        {
            throw new ArgumentException("SafetyStockLevel cannot be negative", nameof(safetyStockLevel));
        }

        if (reorderPoint < 0)
        {
            throw new ArgumentException("ReorderPoint cannot be negative", nameof(reorderPoint));
        }

        if (standardCost < 0)
        {
            throw new ArgumentException("StandardCost cannot be negative", nameof(standardCost));
        }

        if (listPrice < 0)
        {
            throw new ArgumentException("ListPrice cannot be negative", nameof(listPrice));
        }

        if (daysToManufacture < 0)
        {
            throw new ArgumentException("DaysToManufacture cannot be negative", nameof(daysToManufacture));
        }

        Name = name;
        ProductNumber = productNumber;
        MakeFlag = makeFlag;
        FinishedGoodsFlag = finishedGoodsFlag;
        SafetyStockLevel = safetyStockLevel;
        ReorderPoint = reorderPoint;
        StandardCost = standardCost;
        ListPrice = listPrice;
        DaysToManufacture = daysToManufacture;
        SellStartDate = sellStartDate;
    }

    public void UpdateBasicInfo(string name, string productNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(productNumber))
        {
            throw new ArgumentException("ProductNumber cannot be null or empty", nameof(productNumber));
        }

        Name = name;
        ProductNumber = productNumber;
    }

    public void UpdatePricing(decimal standardCost, decimal listPrice)
    {
        if (standardCost < 0)
        {
            throw new ArgumentException("StandardCost cannot be negative", nameof(standardCost));
        }

        if (listPrice < 0)
        {
            throw new ArgumentException("ListPrice cannot be negative", nameof(listPrice));
        }

        StandardCost = standardCost;
        ListPrice = listPrice;
    }

    public void UpdateInventoryLevels(short safetyStockLevel, short reorderPoint)
    {
        if (safetyStockLevel < 0)
        {
            throw new ArgumentException("SafetyStockLevel cannot be negative", nameof(safetyStockLevel));
        }

        if (reorderPoint < 0)
        {
            throw new ArgumentException("ReorderPoint cannot be negative", nameof(reorderPoint));
        }

        SafetyStockLevel = safetyStockLevel;
        ReorderPoint = reorderPoint;
    }

    public void SetColor(string? color)
    {
        Color = color;
    }

    public void SetSize(string? size, string? sizeUnitMeasureCode = null)
    {
        Size = size;
        SizeUnitMeasureCode = sizeUnitMeasureCode;
    }

    public void SetWeight(decimal? weight, string? weightUnitMeasureCode = null)
    {
        if (weight.HasValue && weight.Value < 0)
        {
            throw new ArgumentException("Weight cannot be negative", nameof(weight));
        }

        Weight = weight;
        WeightUnitMeasureCode = weightUnitMeasureCode;
    }

    public void SetProductSubcategory(int? productSubcategoryId)
    {
        ProductSubcategoryID = productSubcategoryId;
    }

    public void Discontinue(DateTime discontinuedDate)
    {
        DiscontinuedDate = discontinuedDate;
    }
}
