using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class OwnerWithdrawalConfiguration : IEntityTypeConfiguration<OwnerWithdrawal>
{
    public void Configure(EntityTypeBuilder<OwnerWithdrawal> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Amount).HasPrecision(15, 2);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("OwnerWithdrawals");
    }
}
