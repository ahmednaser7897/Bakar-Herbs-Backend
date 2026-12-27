using Domain.AppConstants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class CustomerInvoiceConfiguration : IEntityTypeConfiguration<CustomerInvoice>
{
    public void Configure(EntityTypeBuilder<CustomerInvoice> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.InvoiceNumber).HasDefaultValueSql($"NEXT VALUE FOR {MyAppConstants.InvoiceNumberSequence}");
        builder.Property(x => x.CustomerName).HasColumnType("NVARCHAR").HasMaxLength(255);
        builder.Property(x => x.Subtotal).HasPrecision(15, 2);
        builder.Property(x => x.DiscountAmount).HasPrecision(15, 2);
        builder.Property(x => x.Total).HasPrecision(15, 2);

        builder.HasIndex(x => x.InvoiceNumber).IsUnique();

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("CustomerInvoices");
    }
}
