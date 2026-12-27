using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class WorkerAdvanceConfiguration : IEntityTypeConfiguration<WorkerAdvance>
{
    public void Configure(EntityTypeBuilder<WorkerAdvance> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Amount).HasPrecision(15, 2);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        builder.HasOne(x => x.Worker).WithMany().HasForeignKey(x => x.WorkerId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("WorkerAdvances");
    }
}
