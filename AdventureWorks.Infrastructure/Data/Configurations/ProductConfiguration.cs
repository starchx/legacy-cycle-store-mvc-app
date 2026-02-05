using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "SalesLT");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("ProductID")
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.ProductNumber)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(p => p.Color)
            .HasMaxLength(15);

        builder.Property(p => p.StandardCost)
            .HasColumnType("money")
            .IsRequired();

        builder.Property(p => p.ListPrice)
            .HasColumnType("money")
            .IsRequired();

        builder.Property(p => p.Size)
            .HasMaxLength(5);

        builder.Property(p => p.SizeUnitMeasureCode)
            .HasMaxLength(3);

        builder.Property(p => p.WeightUnitMeasureCode)
            .HasMaxLength(3);

        builder.Property(p => p.Weight)
            .HasColumnType("decimal(8, 2)");

        builder.Property(p => p.ProductLine)
            .HasMaxLength(2);

        builder.Property(p => p.Class)
            .HasMaxLength(2);

        builder.Property(p => p.Style)
            .HasMaxLength(2);

        builder.Property(p => p.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();

        builder.Property(p => p.ModifiedDate)
            .IsRequired();

        // Indexes
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.ProductNumber).IsUnique();
        builder.HasIndex(p => p.RowGuid).IsUnique();

        // Ignore navigation properties for now (can be added later if needed)
        builder.Ignore(p => p.DomainEvents);
    }
}
