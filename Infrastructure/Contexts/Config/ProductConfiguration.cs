using Domain.AppConstants;
using Domain.Entities;
using Domain.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.NameAr).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.NameEn).HasColumnType("NVARCHAR").HasMaxLength(255);
        builder.Property(x => x.Description).HasColumnType("NVARCHAR").HasMaxLength(1000);
        builder.Property(x => x.Barcode).HasMaxLength(64).HasDefaultValueSql($"CONVERT(nvarchar(64), NEXT VALUE FOR {MyAppConstants.ProductCodeSequence})");
        builder.Property(x => x.LastPurchaseCost).HasPrecision(15, 4);
        builder.Property(x => x.RetailPrice).HasPrecision(15, 2);
        builder.Property(x => x.WholesalePrice).HasPrecision(15, 2);
        builder.Property(x => x.WholesaleMinQty).HasPrecision(15, 3);
        builder.Property(x => x.SearchName).HasMaxLength(600).HasComputedColumnSql(ArabicSearch.ComputedColumn("NameAr", "NameEn"), stored: true);

        builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Brand).WithMany().HasForeignKey(x => x.BrandId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.BaseUnit).WithMany().HasForeignKey(x => x.BaseUnitId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Barcode).IsUnique().HasFilter("[IsDeleted] = 0 AND [Barcode] IS NOT NULL");

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Products");
    }
}
