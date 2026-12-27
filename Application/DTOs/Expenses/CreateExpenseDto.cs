using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Expenses;

public class CreateExpenseDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    public int ExpenseTypeId { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? ExpenseDate { get; set; }

    public int? WorkerId { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal AdvanceDeducted { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public Expense ToEntit()
    {
        return new Expense
        {
            Id = Id,
            ExpenseTypeId = ExpenseTypeId,
            Amount = Amount,
            ExpenseDate = ExpenseDate!.Value,
            WorkerId = WorkerId,
            AdvanceDeducted = AdvanceDeducted,
            Notes = Notes,
        };
    }
}
