using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class PurchaseInvoiceImageConfiguration : IEntityTypeConfiguration<PurchaseInvoiceImage>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoiceImage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Url).HasColumnType("NVARCHAR").HasMaxLength(500).IsRequired();

        builder.HasOne(x => x.PurchaseInvoice).WithMany(x => x.Images).HasForeignKey(x => x.PurchaseInvoiceId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("PurchaseInvoiceImages");
    }
}
