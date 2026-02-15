using CycleStore.Domain.Constants;

namespace CycleStore.Domain.ValueObjects;

/// <summary>
/// Value object representing product pricing information.
/// Encapsulates standard cost and list price with business rules ensuring pricing integrity.
/// Business Rule: List price must be greater than or equal to standard cost plus minimum markup.
/// </summary>
public sealed class Price : IEquatable<Price>
{
    /// <summary>
    /// Gets the standard cost of the product (manufacturing/acquisition cost).
    /// This is the base cost used for profitability calculations.
    /// </summary>
    public decimal StandardCost { get; }

    /// <summary>
    /// Gets the list price (suggested retail price) of the product.
    /// This is the price displayed to customers before any discounts.
    /// </summary>
    public decimal ListPrice { get; }

    /// <summary>
    /// Gets the profit margin as a percentage.
    /// </summary>
    public decimal ProfitMarginPercentage =>
        StandardCost > 0 ? ((ListPrice - StandardCost) / StandardCost) * 100 : 0;

    /// <summary>
    /// Gets the absolute profit amount.
    /// </summary>
    public decimal ProfitAmount => ListPrice - StandardCost;

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private Price(decimal standardCost, decimal listPrice)
    {
        StandardCost = standardCost;
        ListPrice = listPrice;
    }

    /// <summary>
    /// Creates a new Price value object with validation.
    /// </summary>
    /// <param name="standardCost">The standard cost (must be positive)</param>
    /// <param name="listPrice">The list price (must be positive and greater than standard cost)</param>
    /// <returns>A new Price instance</returns>
    /// <exception cref="ArgumentException">Thrown when prices are invalid</exception>
    public static Price Create(decimal standardCost, decimal listPrice)
    {
        // Validate standard cost
        if (standardCost < ValidationConstants.Product.MinStandardCost)
        {
            throw new ArgumentException(
                $"Standard cost must be at least {ValidationConstants.Product.MinStandardCost:C}.",
                nameof(standardCost));
        }

        if (standardCost > ValidationConstants.Product.MaxPrice)
        {
            throw new ArgumentException(
                $"Standard cost cannot exceed {ValidationConstants.Product.MaxPrice:C}.",
                nameof(standardCost));
        }

        // Validate list price
        if (listPrice < ValidationConstants.Product.MinPrice)
        {
            throw new ArgumentException(
                $"List price must be at least {ValidationConstants.Product.MinPrice:C}.",
                nameof(listPrice));
        }

        if (listPrice > ValidationConstants.Product.MaxPrice)
        {
            throw new ArgumentException(
                $"List price cannot exceed {ValidationConstants.Product.MaxPrice:C}.",
                nameof(listPrice));
        }

        // Business rule: List price must be at least standard cost plus minimum markup
        var minimumListPrice = standardCost * (1 + BusinessRuleConstants.Product.MinimumMarkupPercentage);
        if (listPrice < minimumListPrice)
        {
            throw new ArgumentException(
                $"List price must be at least {minimumListPrice:C} " +
                $"(standard cost {standardCost:C} plus {BusinessRuleConstants.Product.MinimumMarkupPercentage:P0} markup).",
                nameof(listPrice));
        }

        return new Price(standardCost, listPrice);
    }

    /// <summary>
    /// Updates the list price, maintaining standard cost.
    /// </summary>
    public Price WithListPrice(decimal newListPrice)
    {
        return Create(StandardCost, newListPrice);
    }

    /// <summary>
    /// Updates the standard cost, maintaining list price.
    /// </summary>
    public Price WithStandardCost(decimal newStandardCost)
    {
        return Create(newStandardCost, ListPrice);
    }

    /// <summary>
    /// Calculates the discounted price based on a percentage.
    /// </summary>
    /// <param name="discountPercentage">Discount percentage (0.0 to MaximumDiscountPercentage)</param>
    /// <returns>The discounted price amount</returns>
    public decimal CalculateDiscountedPrice(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > BusinessRuleConstants.Product.MaximumDiscountPercentage)
        {
            throw new ArgumentException(
                $"Discount percentage must be between 0% and {BusinessRuleConstants.Product.MaximumDiscountPercentage:P0}.",
                nameof(discountPercentage));
        }

        return ListPrice * (1 - discountPercentage);
    }

    #region Equality Members

    public bool Equals(Price? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return StandardCost == other.StandardCost && ListPrice == other.ListPrice;
    }

    public override bool Equals(object? obj)
    {
        return obj is Price other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StandardCost, ListPrice);
    }

    public static bool operator ==(Price? left, Price? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Price? left, Price? right)
    {
        return !Equals(left, right);
    }

    #endregion

    public override string ToString()
    {
        return $"Cost: {StandardCost:C}, List: {ListPrice:C}, Margin: {ProfitMarginPercentage:F2}%";
    }
}
