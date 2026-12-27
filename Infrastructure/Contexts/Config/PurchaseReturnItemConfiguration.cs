using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class PurchaseReturnItemConfiguration : IEntityTypeConfiguration<PurchaseReturnItem>
{
    public void Configure(EntityTypeBuilder<PurchaseReturnItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.UnitName).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Quantity).HasPrecision(15, 3);
        builder.Property(x => x.UnitPrice).HasPrecision(15, 2);
        builder.Property(x => x.BaseQuantity).HasPrecision(15, 3);
        builder.Property(x => x.LineTotal).HasPrecision(15, 2);

        builder.HasOne(x => x.PurchaseReturn).WithMany(x => x.Items).HasForeignKey(x => x.PurchaseReturnId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ProductPack).WithMany().HasForeignKey(x => x.ProductPackId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("PurchaseReturnItems");
    }
}
