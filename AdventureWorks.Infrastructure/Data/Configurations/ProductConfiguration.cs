using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "Production");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("ProductID");

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.ProductNumber)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(p => p.Color)
            .HasMaxLength(15);

        builder.Property(p => p.StandardCost)
            .HasColumnType("decimal(19,4)");

        builder.Property(p => p.ListPrice)
            .HasColumnType("decimal(19,4)");

        builder.Property(p => p.Weight)
            .HasColumnType("decimal(8,2)");

        builder.Property(p => p.ProductSubcategoryId)
            .HasColumnName("ProductSubcategoryID");

        builder.Property(p => p.ProductModelId)
            .HasColumnName("ProductModelID");

        builder.Property(p => p.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();

        builder.HasIndex(p => p.ProductSubcategoryId);

        builder.HasOne(p => p.Subcategory)
            .WithMany()
            .HasForeignKey(p => p.ProductSubcategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Ignore(p => p.DomainEvents);
    }
}
