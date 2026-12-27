using Application.DTOs.Reports;
using Domain.Entities;

namespace Application.DTOs.Workers;

public class WorkerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal? Salary { get; set; }
    public bool IsActive { get; set; }
    public decimal AdvancesTotal { get; set; }
    public decimal DeductedTotal { get; set; }
    public decimal AdvancesRemaining { get; set; }

    public static WorkerDto FromEntit(Worker model, WorkerTotals? totals)
    {
        return new WorkerDto
        {
            Id = model.Id,
            Name = model.Name,
            Salary = model.Salary,
            IsActive = model.IsActive,
            AdvancesTotal = totals?.AdvancesTotal ?? 0,
            DeductedTotal = totals?.DeductedTotal ?? 0,
            AdvancesRemaining = totals?.Remaining ?? 0,
        };
    }
}
