using Domain.Entities;
using Domain.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.NameAr).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.NameEn).HasColumnType("NVARCHAR").HasMaxLength(255);
        builder.Property(x => x.Description).HasColumnType("NVARCHAR").HasMaxLength(1000);
        builder.Property(x => x.ImageUrl).HasColumnType("NVARCHAR").HasMaxLength(500);
        builder.Property(x => x.SearchName).HasMaxLength(600).HasComputedColumnSql(ArabicSearch.ComputedColumn("NameAr", "NameEn"), stored: true);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Categories");
    }
}
