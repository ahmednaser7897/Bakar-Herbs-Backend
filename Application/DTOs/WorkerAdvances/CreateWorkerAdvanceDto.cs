using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.WorkerAdvances;

public class CreateWorkerAdvanceDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    public int WorkerId { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? AdvanceDate { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public WorkerAdvance ToEntit()
    {
        return new WorkerAdvance
        {
            Id = Id,
            WorkerId = WorkerId,
            Amount = Amount,
            AdvanceDate = AdvanceDate!.Value,
            Notes = Notes,
        };
    }
}
