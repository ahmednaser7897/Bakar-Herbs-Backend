using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class ShortageConfiguration : IEntityTypeConfiguration<Shortage>
{
    public void Configure(EntityTypeBuilder<Shortage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.ItemName).HasColumnType("NVARCHAR").HasMaxLength(255);
        builder.Property(x => x.Quantity).HasPrecision(15, 3);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ResolvedByInvoice).WithMany().HasForeignKey(x => x.ResolvedByInvoiceId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Shortages");
    }
}
