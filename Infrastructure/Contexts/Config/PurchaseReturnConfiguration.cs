using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class PurchaseReturnConfiguration : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Total).HasPrecision(15, 2);
        builder.Property(x => x.RefundAmount).HasPrecision(15, 2);
        builder.Property(x => x.RefundMethod).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        builder.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PurchaseInvoice).WithMany().HasForeignKey(x => x.PurchaseInvoiceId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("PurchaseReturns");
    }
}
