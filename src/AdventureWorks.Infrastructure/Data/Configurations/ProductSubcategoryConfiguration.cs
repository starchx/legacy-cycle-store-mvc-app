using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductSubcategoryConfiguration : IEntityTypeConfiguration<ProductSubcategory>
{
    public void Configure(EntityTypeBuilder<ProductSubcategory> builder)
    {
        builder.ToTable("ProductSubcategory", "Production");
        
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Id)
            .HasColumnName("ProductSubcategoryID");
        
        builder.Property(s => s.ProductCategoryId)
            .HasColumnName("ProductCategoryID")
            .IsRequired();
        
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(s => s.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();
        
        builder.Property(s => s.ModifiedDate)
            .IsRequired();
        
        builder.HasIndex(s => s.Name);
    }
}
