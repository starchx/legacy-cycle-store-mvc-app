using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "Production");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ProductID");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.ProductNumber)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(e => e.Color)
            .HasMaxLength(15);

        builder.Property(e => e.StandardCost)
            .HasColumnType("money");

        builder.Property(e => e.ListPrice)
            .HasColumnType("money");

        builder.Property(e => e.Size)
            .HasMaxLength(5);

        builder.Property(e => e.Weight)
            .HasColumnType("decimal(8,2)");

        builder.Property(e => e.ProductSubcategoryID);
        builder.Property(e => e.ProductModelID);

        builder.Property(e => e.RowGuid)
            .HasColumnName("rowguid")
            .HasDefaultValueSql("NEWID()");

        builder.Property(e => e.ModifiedDate)
            .HasDefaultValueSql("GETDATE()");

        builder.Ignore(e => e.DomainEvents);
    }
}
