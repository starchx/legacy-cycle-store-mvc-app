namespace CycleStore.Domain.Constants;

/// <summary>
/// Contains validation constants for domain entity properties.
/// These constants define the rules and limits for data validation.
/// </summary>
public static class ValidationConstants
{
    /// <summary>
    /// Product validation constants.
    /// </summary>
    public static class Product
    {
        /// <summary>
        /// Maximum length for product name (required field).
        /// </summary>
        public const int MaxNameLength = 50;

        /// <summary>
        /// Maximum length for product number (unique identifier).
        /// </summary>
        public const int MaxProductNumberLength = 25;

        /// <summary>
        /// Maximum length for color description.
        /// </summary>
        public const int MaxColorLength = 15;

        /// <summary>
        /// Maximum length for size description.
        /// </summary>
        public const int MaxSizeLength = 5;

        /// <summary>
        /// Maximum length for unit measure codes.
        /// </summary>
        public const int MaxUnitMeasureCodeLength = 3;

        /// <summary>
        /// Minimum price value for products (must be positive).
        /// </summary>
        public const decimal MinPrice = 0.01m;

        /// <summary>
        /// Maximum price value for products.
        /// </summary>
        public const decimal MaxPrice = 999999.99m;

        /// <summary>
        /// Minimum standard cost value.
        /// </summary>
        public const decimal MinStandardCost = 0.01m;

        /// <summary>
        /// Minimum weight value (in specified units).
        /// </summary>
        public const decimal MinWeight = 0.01m;

        /// <summary>
        /// Maximum weight value (in specified units).
        /// </summary>
        public const decimal MaxWeight = 99999.99m;

        /// <summary>
        /// Minimum safety stock level.
        /// </summary>
        public const short MinSafetyStockLevel = 0;

        /// <summary>
        /// Maximum safety stock level.
        /// </summary>
        public const short MaxSafetyStockLevel = 32767;

        /// <summary>
        /// Minimum reorder point.
        /// </summary>
        public const short MinReorderPoint = 0;

        /// <summary>
        /// Maximum reorder point.
        /// </summary>
        public const short MaxReorderPoint = 32767;

        /// <summary>
        /// Minimum days to manufacture.
        /// </summary>
        public const int MinDaysToManufacture = 0;

        /// <summary>
        /// Maximum days to manufacture.
        /// </summary>
        public const int MaxDaysToManufacture = 365;
    }

    /// <summary>
    /// Product category validation constants.
    /// </summary>
    public static class Category
    {
        /// <summary>
        /// Maximum length for category name (required field).
        /// </summary>
        public const int MaxNameLength = 50;

        /// <summary>
        /// Minimum length for category name.
        /// </summary>
        public const int MinNameLength = 1;
    }

    /// <summary>
    /// Product subcategory validation constants.
    /// </summary>
    public static class Subcategory
    {
        /// <summary>
        /// Maximum length for subcategory name (required field).
        /// </summary>
        public const int MaxNameLength = 50;

        /// <summary>
        /// Minimum length for subcategory name.
        /// </summary>
        public const int MinNameLength = 1;
    }
}
