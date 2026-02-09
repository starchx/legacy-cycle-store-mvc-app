using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("ProductCategory", "Production");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ProductCategoryID");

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
