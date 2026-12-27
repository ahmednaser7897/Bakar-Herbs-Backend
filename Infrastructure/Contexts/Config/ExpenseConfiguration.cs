using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Contexts.Config;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn(1, 1);

        builder.Property(x => x.Amount).HasPrecision(15, 2);
        builder.Property(x => x.AdvanceDeducted).HasPrecision(15, 2);
        builder.Property(x => x.Notes).HasColumnType("NVARCHAR").HasMaxLength(1000);

        builder.HasOne(x => x.ExpenseType).WithMany().HasForeignKey(x => x.ExpenseTypeId)
            .IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Worker).WithMany().HasForeignKey(x => x.WorkerId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ExpenseDate);

        // Exclude soft-deleted rows from all queries by default.
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable("Expenses");
    }
}
