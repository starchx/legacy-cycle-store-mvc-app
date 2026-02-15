using CycleStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleStore.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the ProductCategory entity.
/// Maps the ProductCategory domain entity to the database schema using Fluent API.
/// </summary>
public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        // Table mapping
        builder.ToTable("ProductCategory", "Production");

        // Primary key
        builder.HasKey(pc => pc.Id);
        builder.Property(pc => pc.Id)
            .HasColumnName("ProductCategoryID")
            .ValueGeneratedOnAdd();

        // Basic properties
        builder.Property(pc => pc.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("Name");

        // Audit properties
        builder.Property(pc => pc.CreatedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(pc => pc.ModifiedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(pc => pc.RowGuid)
            .IsRequired()
            .HasColumnName("rowguid")
            .HasDefaultValueSql("NEWID()");

        // Indexes
        builder.HasIndex(pc => pc.Name)
            .HasDatabaseName("AK_ProductCategory_Name")
            .IsUnique();

        builder.HasIndex(pc => pc.RowGuid)
            .HasDatabaseName("AK_ProductCategory_rowguid")
            .IsUnique();

        // Ignore computed properties and collections
        builder.Ignore(pc => pc.SubcategoryIds);
        builder.Ignore(pc => pc.SubcategoryCount);
    }
}
