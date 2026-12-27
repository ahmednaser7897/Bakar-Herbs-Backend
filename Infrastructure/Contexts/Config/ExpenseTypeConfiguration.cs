using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class ExpenseTypeConfiguration : IEntityTypeConfiguration<ExpenseType>
{
    public void Configure(EntityTypeBuilder<ExpenseType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.NameAr).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.NameEn).HasColumnType("NVARCHAR").HasMaxLength(255);

        builder.HasData(
            new ExpenseType { Id = 1, NameAr = "إيجار", NameEn = "Rent", CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ExpenseType { Id = 2, NameAr = "عمالة", NameEn = "Labor", CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ExpenseType { Id = 3, NameAr = "نقل بضاعة", NameEn = "Transport", CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ExpenseType { Id = 4, NameAr = "كهرباء ومياه", NameEn = "Utilities", CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) },
            new ExpenseType { Id = 5, NameAr = "أخرى", NameEn = "Other", CreatedAt = new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero) });

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("ExpenseTypes");
    }
}
