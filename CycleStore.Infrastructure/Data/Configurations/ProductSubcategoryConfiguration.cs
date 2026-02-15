using CycleStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleStore.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the ProductSubcategory entity.
/// Maps the ProductSubcategory domain entity to the database schema using Fluent API.
/// </summary>
public class ProductSubcategoryConfiguration : IEntityTypeConfiguration<ProductSubcategory>
{
    public void Configure(EntityTypeBuilder<ProductSubcategory> builder)
    {
        // Table mapping
        builder.ToTable("ProductSubcategory", "Production");

        // Primary key
        builder.HasKey(ps => ps.Id);
        builder.Property(ps => ps.Id)
            .HasColumnName("ProductSubcategoryID")
            .ValueGeneratedOnAdd();

        // Basic properties
        builder.Property(ps => ps.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("Name");

        // Foreign key
        builder.Property(ps => ps.ProductCategoryId)
            .IsRequired()
            .HasColumnName("ProductCategoryID");

        // Audit properties
        builder.Property(ps => ps.CreatedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(ps => ps.ModifiedDate)
            .IsRequired()
            .HasColumnName("ModifiedDate")
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(ps => ps.RowGuid)
            .IsRequired()
            .HasColumnName("rowguid")
            .HasDefaultValueSql("NEWID()");

        // Indexes
        builder.HasIndex(ps => ps.Name)
            .HasDatabaseName("AK_ProductSubcategory_Name")
            .IsUnique();

        builder.HasIndex(ps => ps.RowGuid)
            .HasDatabaseName("AK_ProductSubcategory_rowguid")
            .IsUnique();

        // Performance index for frequently queried foreign key
        builder.HasIndex(ps => ps.ProductCategoryId)
            .HasDatabaseName("IX_ProductSubcategory_ProductCategoryID");

        // Foreign key relationship with ProductCategory
        builder.HasOne<ProductCategory>()
            .WithMany()
            .HasForeignKey(ps => ps.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ProductSubcategory_ProductCategory_ProductCategoryID");

        // Ignore computed properties and collections
        builder.Ignore(ps => ps.ProductIds);
        builder.Ignore(ps => ps.ProductCount);
    }
}
