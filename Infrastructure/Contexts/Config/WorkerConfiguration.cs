using Domain.Entities;
using Domain.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class WorkerConfiguration : IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Name).HasColumnType("NVARCHAR").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Salary).HasPrecision(15, 2);
        builder.Property(x => x.SearchName).HasMaxLength(600).HasComputedColumnSql(ArabicSearch.ComputedColumn("Name"), stored: true);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Workers");
    }
}
