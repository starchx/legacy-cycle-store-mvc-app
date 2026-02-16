using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductSubcategoryConfiguration : IEntityTypeConfiguration<ProductSubcategory>
{
    public void Configure(EntityTypeBuilder<ProductSubcategory> builder)
    {
        builder.ToTable("ProductSubcategory", "Production");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasColumnName("ProductSubcategoryID");
        
        builder.Property(e => e.ProductCategoryID)
            .IsRequired();
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        // Ignore audit fields that come from BaseAuditableEntity but don't exist in the legacy database
        builder.Ignore(e => e.Created);
        builder.Ignore(e => e.CreatedBy);
        builder.Ignore(e => e.LastModified);
        builder.Ignore(e => e.LastModifiedBy);
    }
}
