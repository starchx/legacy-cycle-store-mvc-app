using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("ProductCategory", "Production");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Id)
            .HasColumnName("ProductCategoryID");
        
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(c => c.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();
        
        builder.Property(c => c.ModifiedDate)
            .IsRequired();
        
        builder.HasMany(c => c.ProductSubcategories)
            .WithOne(s => s.ProductCategory)
            .HasForeignKey(s => s.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(c => c.Name);
    }
}
