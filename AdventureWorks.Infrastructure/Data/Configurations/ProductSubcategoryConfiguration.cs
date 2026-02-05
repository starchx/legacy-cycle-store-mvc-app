using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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

        builder.Ignore(s => s.DomainEvents);
    }
}
