using CycleStore.Domain.Constants;

namespace CycleStore.Domain.ValueObjects;

/// <summary>
/// Value object representing product physical dimensions.
/// Encapsulates size, weight, and measurement units for a product.
/// </summary>
public sealed class ProductDimensions : IEquatable<ProductDimensions>
{
    /// <summary>
    /// Gets the size description of the product (e.g., "L", "XL", "48", "58").
    /// </summary>
    public string? Size { get; }

    /// <summary>
    /// Gets the unit of measure code for size (e.g., "CM" for centimeters).
    /// </summary>
    public string? SizeUnitMeasureCode { get; }

    /// <summary>
    /// Gets the weight of the product.
    /// </summary>
    public decimal? Weight { get; }

    /// <summary>
    /// Gets the unit of measure code for weight (e.g., "LB" for pounds, "G" for grams).
    /// </summary>
    public string? WeightUnitMeasureCode { get; }

    /// <summary>
    /// Gets whether this product has size information.
    /// </summary>
    public bool HasSize => !string.IsNullOrWhiteSpace(Size);

    /// <summary>
    /// Gets whether this product has weight information.
    /// </summary>
    public bool HasWeight => Weight.HasValue && Weight.Value > 0;

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private ProductDimensions(string? size, string? sizeUnitMeasureCode, decimal? weight, string? weightUnitMeasureCode)
    {
        Size = size;
        SizeUnitMeasureCode = sizeUnitMeasureCode;
        Weight = weight;
        WeightUnitMeasureCode = weightUnitMeasureCode;
    }

    /// <summary>
    /// Creates a new ProductDimensions value object with validation.
    /// </summary>
    /// <param name="size">Product size (optional)</param>
    /// <param name="sizeUnitMeasureCode">Size unit measure code (optional)</param>
    /// <param name="weight">Product weight (optional)</param>
    /// <param name="weightUnitMeasureCode">Weight unit measure code (optional)</param>
    /// <returns>A new ProductDimensions instance</returns>
    /// <exception cref="ArgumentException">Thrown when dimensions are invalid</exception>
    public static ProductDimensions Create(
        string? size = null,
        string? sizeUnitMeasureCode = null,
        decimal? weight = null,
        string? weightUnitMeasureCode = null)
    {
        // Validate size
        if (!string.IsNullOrWhiteSpace(size))
        {
            if (size.Length > ValidationConstants.Product.MaxSizeLength)
            {
                throw new ArgumentException(
                    $"Size cannot exceed {ValidationConstants.Product.MaxSizeLength} characters.",
                    nameof(size));
            }
        }

        // Validate size unit measure code
        if (!string.IsNullOrWhiteSpace(sizeUnitMeasureCode))
        {
            if (sizeUnitMeasureCode.Length > ValidationConstants.Product.MaxUnitMeasureCodeLength)
            {
                throw new ArgumentException(
                    $"Size unit measure code cannot exceed {ValidationConstants.Product.MaxUnitMeasureCodeLength} characters.",
                    nameof(sizeUnitMeasureCode));
            }
        }

        // Validate weight
        if (weight.HasValue)
        {
            if (weight.Value < ValidationConstants.Product.MinWeight)
            {
                throw new ArgumentException(
                    $"Weight must be at least {ValidationConstants.Product.MinWeight}.",
                    nameof(weight));
            }

            if (weight.Value > ValidationConstants.Product.MaxWeight)
            {
                throw new ArgumentException(
                    $"Weight cannot exceed {ValidationConstants.Product.MaxWeight}.",
                    nameof(weight));
            }

            // Business rule: If weight is specified, weight unit must be specified
            if (string.IsNullOrWhiteSpace(weightUnitMeasureCode))
            {
                throw new ArgumentException(
                    "Weight unit measure code is required when weight is specified.",
                    nameof(weightUnitMeasureCode));
            }
        }

        // Validate weight unit measure code
        if (!string.IsNullOrWhiteSpace(weightUnitMeasureCode))
        {
            if (weightUnitMeasureCode.Length > ValidationConstants.Product.MaxUnitMeasureCodeLength)
            {
                throw new ArgumentException(
                    $"Weight unit measure code cannot exceed {ValidationConstants.Product.MaxUnitMeasureCodeLength} characters.",
                    nameof(weightUnitMeasureCode));
            }

            // Business rule: If weight unit is specified, weight must be specified
            if (!weight.HasValue || weight.Value <= 0)
            {
                throw new ArgumentException(
                    "Weight is required when weight unit measure code is specified.",
                    nameof(weight));
            }
        }

        return new ProductDimensions(size, sizeUnitMeasureCode, weight, weightUnitMeasureCode);
    }

    /// <summary>
    /// Creates dimensions with no size or weight information.
    /// </summary>
    public static ProductDimensions Empty() => new(null, null, null, null);

    #region Equality Members

    public bool Equals(ProductDimensions? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Size == other.Size &&
               SizeUnitMeasureCode == other.SizeUnitMeasureCode &&
               Weight == other.Weight &&
               WeightUnitMeasureCode == other.WeightUnitMeasureCode;
    }

    public override bool Equals(object? obj)
    {
        return obj is ProductDimensions other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Size, SizeUnitMeasureCode, Weight, WeightUnitMeasureCode);
    }

    public static bool operator ==(ProductDimensions? left, ProductDimensions? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ProductDimensions? left, ProductDimensions? right)
    {
        return !Equals(left, right);
    }

    #endregion

    public override string ToString()
    {
        var parts = new List<string>();

        if (HasSize)
        {
            parts.Add(string.IsNullOrWhiteSpace(SizeUnitMeasureCode)
                ? $"Size: {Size}"
                : $"Size: {Size} {SizeUnitMeasureCode}");
        }

        if (HasWeight)
        {
            parts.Add($"Weight: {Weight} {WeightUnitMeasureCode}");
        }

        return parts.Count > 0 ? string.Join(", ", parts) : "No dimensions";
    }
}
