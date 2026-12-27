using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class ProductUnitConfiguration : IEntityTypeConfiguration<ProductUnit>
{
    public void Configure(EntityTypeBuilder<ProductUnit> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.NameAr).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.NameEn).HasColumnType("NVARCHAR").HasMaxLength(255);
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);

        builder.HasData(
            new ProductUnit { Id = 1, NameAr = "كيلو", NameEn = "Kilo", Type = UnitType.Weight, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 2, NameAr = "قطعة", NameEn = "Piece", Type = UnitType.Piece, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 3, NameAr = "إزازة", NameEn = "Bottle", Type = UnitType.Piece, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 4, NameAr = "كيس", NameEn = "Bag", Type = UnitType.Piece, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 5, NameAr = "علبة", NameEn = "Box", Type = UnitType.Piece, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 6, NameAr = "باكتة", NameEn = "Packet", Type = UnitType.Pack, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 7, NameAr = "كرتونة", NameEn = "Carton", Type = UnitType.Pack, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ProductUnit { Id = 8, NameAr = "شيكارة", NameEn = "Sack", Type = UnitType.Pack, CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) });

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Units");
    }
}
