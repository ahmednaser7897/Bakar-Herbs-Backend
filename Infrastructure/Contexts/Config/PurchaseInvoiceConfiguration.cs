using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.DiscountAmount).HasPrecision(15, 2);
        builder.Property(x => x.Total).HasPrecision(15, 2);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        builder.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.InvoiceDate);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("PurchaseInvoices");
    }
}
