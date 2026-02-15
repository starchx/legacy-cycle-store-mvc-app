namespace CycleStore.Domain.Constants;

/// <summary>
/// Contains business rule constants that define the core business logic constraints.
/// These constants represent business policies and invariants that must be enforced.
/// </summary>
public static class BusinessRuleConstants
{
    /// <summary>
    /// Product-related business rules.
    /// </summary>
    public static class Product
    {
        /// <summary>
        /// Markup percentage to apply to standard cost to calculate minimum list price.
        /// List price should be at least standard cost plus this markup.
        /// </summary>
        public const decimal MinimumMarkupPercentage = 0.10m; // 10%

        /// <summary>
        /// Maximum discount percentage allowed on list price.
        /// </summary>
        public const decimal MaximumDiscountPercentage = 0.50m; // 50%

        /// <summary>
        /// Days before sell start date that a product can be created.
        /// </summary>
        public const int MaxDaysBeforeSellStart = 180;

        /// <summary>
        /// Default days to manufacture if not specified.
        /// </summary>
        public const int DefaultDaysToManufacture = 1;

        /// <summary>
        /// Indicates whether products must have a subcategory assigned.
        /// </summary>
        public const bool RequireSubcategory = false;

        /// <summary>
        /// Indicates whether finished goods must have a model assigned.
        /// </summary>
        public const bool FinishedGoodsRequireModel = true;

        /// <summary>
        /// Minimum days between sell start and sell end dates.
        /// </summary>
        public const int MinimumSellPeriodDays = 1;

        /// <summary>
        /// Safety stock level multiplier for reorder point calculation.
        /// Reorder point should typically be at least this multiple of safety stock.
        /// </summary>
        public const decimal ReorderPointMultiplier = 1.5m;
    }

    /// <summary>
    /// Inventory-related business rules.
    /// </summary>
    public static class Inventory
    {
        /// <summary>
        /// Indicates whether inventory can go negative (backorders allowed).
        /// </summary>
        public const bool AllowNegativeInventory = false;

        /// <summary>
        /// Default safety stock level for new products.
        /// </summary>
        public const short DefaultSafetyStockLevel = 100;

        /// <summary>
        /// Default reorder point for new products.
        /// </summary>
        public const short DefaultReorderPoint = 150;
    }

    /// <summary>
    /// Category-related business rules.
    /// </summary>
    public static class Category
    {
        /// <summary>
        /// Indicates whether categories can be deleted if they have subcategories.
        /// </summary>
        public const bool AllowDeleteWithSubcategories = false;

        /// <summary>
        /// Indicates whether category names must be unique.
        /// </summary>
        public const bool RequireUniqueNames = true;
    }

    /// <summary>
    /// Subcategory-related business rules.
    /// </summary>
    public static class Subcategory
    {
        /// <summary>
        /// Indicates whether subcategories can be deleted if they have products.
        /// </summary>
        public const bool AllowDeleteWithProducts = false;

        /// <summary>
        /// Indicates whether subcategory names must be unique within a category.
        /// </summary>
        public const bool RequireUniqueNamesPerCategory = true;
    }
}
