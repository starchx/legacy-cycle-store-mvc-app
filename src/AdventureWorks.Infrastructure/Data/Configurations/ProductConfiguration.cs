using AdventureWorks.Domain.Entities;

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
        
        builder.Property(p => p.Size)
            .HasMaxLength(5);
        
        builder.Property(p => p.ProductLine)
            .HasMaxLength(2);
        
        builder.Property(p => p.Class)
            .HasMaxLength(2);
        
        builder.Property(p => p.Style)
            .HasMaxLength(2);
        
        builder.Property(p => p.StandardCost)
            .HasColumnType("money");
        
        builder.Property(p => p.ListPrice)
            .HasColumnType("money");
        
        builder.Property(p => p.Weight)
            .HasColumnType("decimal(8, 2)");
        
        builder.Property(p => p.ProductSubcategoryId)
            .HasColumnName("ProductSubcategoryID");
        
        builder.Property(p => p.ProductModelId)
            .HasColumnName("ProductModelID");
        
        builder.Property(p => p.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();
        
        builder.Property(p => p.ModifiedDate)
            .IsRequired();
        
        builder.HasOne(p => p.ProductSubcategory)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.ProductSubcategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.ProductNumber).IsUnique();
    }
}
