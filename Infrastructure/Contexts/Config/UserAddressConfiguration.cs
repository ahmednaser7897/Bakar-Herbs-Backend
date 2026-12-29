using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Label).HasColumnType("NVARCHAR").HasMaxLength(100);
        builder.Property(x => x.Country).HasColumnType("NVARCHAR").HasMaxLength(100).IsRequired();
        builder.Property(x => x.City).HasColumnType("NVARCHAR").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Area).HasColumnType("NVARCHAR").HasMaxLength(100);
        builder.Property(x => x.Description).HasColumnType("NVARCHAR").HasMaxLength(500);
        // 6 digits after the point is about 10 centimeters
        builder.Property(x => x.Latitude).HasPrecision(9, 6);
        builder.Property(x => x.Longitude).HasPrecision(9, 6);
        builder.Property(x => x.Phone).HasMaxLength(20);

        builder.HasOne(x => x.User).WithMany(x => x.Addresses).HasForeignKey(x => x.UserId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("UserAddresses");
    }
}
