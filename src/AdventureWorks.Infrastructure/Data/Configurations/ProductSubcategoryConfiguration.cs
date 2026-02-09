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
        builder.Property(e => e.Id).HasColumnName("ProductSubcategoryID");

        builder.Property(e => e.ProductCategoryID)
            .IsRequired();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.RowGuid)
            .HasColumnName("rowguid")
            .HasDefaultValueSql("NEWID()");

        builder.Property(e => e.ModifiedDate)
            .HasDefaultValueSql("GETDATE()");

        builder.Ignore(e => e.DomainEvents);
    }
}
