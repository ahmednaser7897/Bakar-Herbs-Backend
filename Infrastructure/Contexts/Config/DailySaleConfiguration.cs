using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class DailySaleConfiguration : IEntityTypeConfiguration<DailySale>
{
    public void Configure(EntityTypeBuilder<DailySale> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.CashAmount).HasPrecision(15, 2);
        builder.Property(x => x.WalletAmount).HasPrecision(15, 2);
        builder.Property(x => x.InstapayAmount).HasPrecision(15, 2);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        // The filter lets a deleted day be entered again
        builder.HasIndex(x => x.SaleDate).IsUnique().HasFilter("[IsDeleted] = 0");

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("DailySales");
    }
}
