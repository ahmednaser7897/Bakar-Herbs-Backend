using Domain.Entities;

namespace Application.DTOs.WorkerAdvances;

public class WorkerAdvanceDto
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly AdvanceDate { get; set; }
    public string? Notes { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static WorkerAdvanceDto FromEntit(WorkerAdvance model, IReadOnlyDictionary<string, string> names)
    {
        return new WorkerAdvanceDto
        {
            Id = model.Id,
            WorkerId = model.WorkerId,
            WorkerName = model.Worker?.Name ?? "",
            Amount = model.Amount,
            AdvanceDate = model.AdvanceDate,
            Notes = model.Notes,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
