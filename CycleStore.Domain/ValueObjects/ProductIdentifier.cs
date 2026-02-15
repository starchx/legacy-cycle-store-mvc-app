using CycleStore.Domain.Constants;

namespace CycleStore.Domain.ValueObjects;

/// <summary>
/// Value object representing a unique product identifier/number.
/// Encapsulates the business logic for product numbering schemes.
/// Business Rule: Product numbers must be unique across all products and follow a specific format.
/// </summary>
public sealed class ProductIdentifier : IEquatable<ProductIdentifier>
{
    /// <summary>
    /// Gets the product number (unique identifier).
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private ProductIdentifier(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new ProductIdentifier value object with validation.
    /// </summary>
    /// <param name="productNumber">The product number (must be unique and valid format)</param>
    /// <returns>A new ProductIdentifier instance</returns>
    /// <exception cref="ArgumentException">Thrown when product number is invalid</exception>
    public static ProductIdentifier Create(string productNumber)
    {
        // Validate product number is not null or whitespace
        if (string.IsNullOrWhiteSpace(productNumber))
        {
            throw new ArgumentException("Product number cannot be empty.", nameof(productNumber));
        }

        // Trim the product number
        productNumber = productNumber.Trim();

        // Validate length
        if (productNumber.Length > ValidationConstants.Product.MaxProductNumberLength)
        {
            throw new ArgumentException(
                $"Product number cannot exceed {ValidationConstants.Product.MaxProductNumberLength} characters.",
                nameof(productNumber));
        }

        // Validate format: Product numbers should contain only alphanumeric characters and hyphens
        if (!IsValidFormat(productNumber))
        {
            throw new ArgumentException(
                "Product number must contain only letters, numbers, and hyphens.",
                nameof(productNumber));
        }

        return new ProductIdentifier(productNumber);
    }

    /// <summary>
    /// Validates the product number format.
    /// </summary>
    private static bool IsValidFormat(string productNumber)
    {
        // Allow alphanumeric characters and hyphens only
        foreach (var c in productNumber)
        {
            if (!char.IsLetterOrDigit(c) && c != '-')
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Checks if this product number follows the typical format for a specific product type.
    /// Example formats: "BK-R19B-58" for bikes, "CA-5965" for components, etc.
    /// </summary>
    public bool HasStandardFormat()
    {
        // Standard format typically has at least one hyphen separating segments
        return Value.Contains('-');
    }

    /// <summary>
    /// Extracts the prefix from the product number if it follows standard format.
    /// For example, "BK-R19B-58" returns "BK", "CA-5965" returns "CA".
    /// </summary>
    public string? GetPrefix()
    {
        var hyphenIndex = Value.IndexOf('-');
        return hyphenIndex > 0 ? Value[..hyphenIndex] : null;
    }

    #region Equality Members

    public bool Equals(ProductIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj)
    {
        return obj is ProductIdentifier other && Equals(other);
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Value);
    }

    public static bool operator ==(ProductIdentifier? left, ProductIdentifier? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ProductIdentifier? left, ProductIdentifier? right)
    {
        return !Equals(left, right);
    }

    #endregion

    public override string ToString() => Value;

    /// <summary>
    /// Implicit conversion to string for convenience.
    /// </summary>
    public static implicit operator string(ProductIdentifier identifier) => identifier.Value;
}
