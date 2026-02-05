using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class ProductSubcategoryConfiguration : IEntityTypeConfiguration<ProductSubcategory>
{
    public void Configure(EntityTypeBuilder<ProductSubcategory> builder)
    {
        builder.ToTable("ProductSubcategory", "SalesLT");

        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Id)
            .HasColumnName("ProductSubcategoryID")
            .ValueGeneratedOnAdd();

        builder.Property(ps => ps.ProductCategoryID)
            .IsRequired();

        builder.Property(ps => ps.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ps => ps.RowGuid)
            .HasColumnName("rowguid")
            .IsRequired();

        builder.Property(ps => ps.ModifiedDate)
            .IsRequired();

        // Indexes
        builder.HasIndex(ps => ps.Name);
        builder.HasIndex(ps => ps.RowGuid).IsUnique();

        // Ignore domain events
        builder.Ignore(ps => ps.DomainEvents);

        // Foreign key relationship (optional - can be configured if needed)
        // builder.HasOne<ProductCategory>()
        //     .WithMany()
        //     .HasForeignKey(ps => ps.ProductCategoryID);
    }
}
