using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("ProductCategory", "SalesLT");

        builder.HasKey(pc => pc.Id);

        builder.Property(pc => pc.Id)
            .HasColumnName("ProductCategoryID")
            .ValueGeneratedOnAdd();

        builder.Property(pc => pc.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(pc => pc.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();

        builder.Property(pc => pc.ModifiedDate)
            .IsRequired();

        // Indexes
        builder.HasIndex(pc => pc.Name);
        builder.HasIndex(pc => pc.RowGuid).IsUnique();

        // Ignore navigation properties and domain events
        builder.Ignore(pc => pc.ProductSubcategories);
        builder.Ignore(pc => pc.DomainEvents);
    }
}
