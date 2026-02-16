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
        
        builder.Property(e => e.Id)
            .HasColumnName("ProductID");
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(e => e.ProductNumber)
            .IsRequired()
            .HasMaxLength(25);
        
        builder.Property(e => e.MakeFlag)
            .IsRequired();
        
        builder.Property(e => e.FinishedGoodsFlag)
            .IsRequired();
        
        builder.Property(e => e.Color)
            .HasMaxLength(15);
        
        builder.Property(e => e.SafetyStockLevel)
            .IsRequired();
        
        builder.Property(e => e.ReorderPoint)
            .IsRequired();
        
        builder.Property(e => e.StandardCost)
            .IsRequired()
            .HasColumnType("decimal(19, 4)");
        
        builder.Property(e => e.ListPrice)
            .IsRequired()
            .HasColumnType("decimal(19, 4)");
        
        builder.Property(e => e.Size)
            .HasMaxLength(5);
        
        builder.Property(e => e.SizeUnitMeasureCode)
            .HasMaxLength(3);
        
        builder.Property(e => e.WeightUnitMeasureCode)
            .HasMaxLength(3);
        
        builder.Property(e => e.Weight)
            .HasColumnType("decimal(8, 2)");
        
        builder.Property(e => e.DaysToManufacture)
            .IsRequired();
        
        builder.Property(e => e.ProductLine)
            .HasMaxLength(2);
        
        builder.Property(e => e.Class)
            .HasMaxLength(2);
        
        builder.Property(e => e.Style)
            .HasMaxLength(2);
        
        builder.Property(e => e.ProductSubcategoryID);
        
        builder.Property(e => e.ProductModelID);
        
        builder.Property(e => e.SellStartDate)
            .IsRequired();
        
        builder.Property(e => e.SellEndDate);
        
        builder.Property(e => e.DiscontinuedDate);
        
        // Ignore audit fields that come from BaseAuditableEntity but don't exist in the legacy database
        builder.Ignore(e => e.Created);
        builder.Ignore(e => e.CreatedBy);
        builder.Ignore(e => e.LastModified);
        builder.Ignore(e => e.LastModifiedBy);
    }
}
