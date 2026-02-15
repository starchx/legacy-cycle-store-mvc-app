using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;
using CycleStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleStore.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the Product entity.
/// Maps the Product domain entity to the database schema using Fluent API.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Table mapping
        builder.ToTable("Product", "Production");

        // Primary key
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasColumnName("ProductID")
            .ValueGeneratedOnAdd();

        // Basic properties
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("Name");

        builder.Property(p => p.MakeFlag)
            .IsRequired()
            .HasColumnName("MakeFlag")
            .HasDefaultValue(true);

        builder.Property(p => p.FinishedGoodsFlag)
            .IsRequired()
            .HasColumnName("FinishedGoodsFlag")
            .HasDefaultValue(true);

        builder.Property(p => p.Color)
            .HasMaxLength(15)
            .HasColumnName("Color");

        builder.Property(p => p.SafetyStockLevel)
            .IsRequired()
            .HasColumnName("SafetyStockLevel");

        builder.Property(p => p.ReorderPoint)
            .IsRequired()
            .HasColumnName("ReorderPoint");

        builder.Property(p => p.DaysToManufacture)
            .IsRequired()
            .HasColumnName("DaysToManufacture")
            .HasDefaultValue(0);

        // Enum properties - stored as single character strings
        builder.Property(p => p.ProductLine)
            .HasMaxLength(2)
            .HasColumnName("ProductLine")
            .HasConversion(
                v => v.HasValue ? v.Value.ToString() : null,
                v => string.IsNullOrEmpty(v) ? (ProductLine?)null : Enum.Parse<ProductLine>(v));

        builder.Property(p => p.Class)
            .HasMaxLength(2)
            .HasColumnName("Class")
            .HasConversion(
                v => v.HasValue ? v.Value.ToString() : null,
                v => string.IsNullOrEmpty(v) ? (ProductClass?)null : Enum.Parse<ProductClass>(v));

        builder.Property(p => p.Style)
            .HasMaxLength(2)
            .HasColumnName("Style")
            .HasConversion(
                v => v.HasValue ? v.Value.ToString() : null,
                v => string.IsNullOrEmpty(v) ? (ProductStyle?)null : Enum.Parse<ProductStyle>(v));

        // Foreign keys
        builder.Property(p => p.ProductSubcategoryId)
            .HasColumnName("ProductSubcategoryID");

        builder.Property(p => p.ProductModelId)
            .HasColumnName("ProductModelID");

        // Date properties
        builder.Property(p => p.SellStartDate)
            .IsRequired()
            .HasColumnName("SellStartDate")
            .HasColumnType("datetime");

        builder.Property(p => p.SellEndDate)
            .HasColumnName("SellEndDate")
            .HasColumnType("datetime");

        builder.Property(p => p.DiscontinuedDate)
            .HasColumnName("DiscontinuedDate")
            .HasColumnType("datetime");

        // Audit properties
        builder.Property(p => p.CreatedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(p => p.ModifiedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(p => p.RowGuid)
            .IsRequired()
            .HasColumnName("rowguid")
            .HasDefaultValueSql("NEWID()");

        // Configure ProductNumber value object (owned entity pattern)
        builder.OwnsOne(p => p.ProductNumber, pn =>
        {
            pn.Property(x => x.Value)
                .IsRequired()
                .HasMaxLength(25)
                .HasColumnName("ProductNumber");

            // Create unique index on ProductNumber
            pn.WithOwner();
        });

        // Configure Price value object (owned entity pattern)
        builder.OwnsOne(p => p.Price, price =>
        {
            price.Property(x => x.StandardCost)
                .IsRequired()
                .HasColumnName("StandardCost")
                .HasColumnType("money")
                .HasPrecision(19, 4);

            price.Property(x => x.ListPrice)
                .IsRequired()
                .HasColumnName("ListPrice")
                .HasColumnType("money")
                .HasPrecision(19, 4);

            price.WithOwner();
        });

        // Configure ProductDimensions value object (owned entity pattern)
        builder.OwnsOne(p => p.Dimensions, dims =>
        {
            dims.Property(x => x.Size)
                .HasMaxLength(5)
                .HasColumnName("Size");

            dims.Property(x => x.SizeUnitMeasureCode)
                .HasMaxLength(3)
                .HasColumnName("SizeUnitMeasureCode");

            dims.Property(x => x.Weight)
                .HasColumnName("Weight")
                .HasColumnType("decimal(8,2)");

            dims.Property(x => x.WeightUnitMeasureCode)
                .HasMaxLength(3)
                .HasColumnName("WeightUnitMeasureCode");

            dims.WithOwner();
        });

        // Indexes
        builder.HasIndex(p => p.Name)
            .HasDatabaseName("AK_Product_Name")
            .IsUnique();

        // Create index on ProductNumber through the owned entity
        builder.HasIndex("ProductNumber_Value")
            .HasDatabaseName("AK_Product_ProductNumber")
            .IsUnique();

        builder.HasIndex(p => p.RowGuid)
            .HasDatabaseName("AK_Product_rowguid")
            .IsUnique();

        // Performance indexes for frequently queried columns
        builder.HasIndex(p => p.ProductSubcategoryId)
            .HasDatabaseName("IX_Product_ProductSubcategoryID")
            .HasFilter("[ProductSubcategoryID] IS NOT NULL");

        builder.HasIndex(p => new { p.SellStartDate, p.SellEndDate, p.DiscontinuedDate })
            .HasDatabaseName("IX_Product_SellDates")
            .HasFilter("[DiscontinuedDate] IS NULL");

        builder.HasIndex(p => p.Color)
            .HasDatabaseName("IX_Product_Color")
            .HasFilter("[Color] IS NOT NULL");

        // Ignore domain events collection (not persisted)
        builder.Ignore(p => p.DomainEvents);
        builder.Ignore(p => p.IsActive);
        builder.Ignore(p => p.IsDiscontinued);
    }
}
