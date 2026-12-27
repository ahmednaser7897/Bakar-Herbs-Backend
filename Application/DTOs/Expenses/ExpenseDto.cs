using Domain.Entities;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Expenses;

public class ExpenseDto
{
    public int Id { get; set; }
    public int ExpenseTypeId { get; set; }
    public string ExpenseTypeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public int? WorkerId { get; set; }
    public string? WorkerName { get; set; }
    public decimal AdvanceDeducted { get; set; }
    public decimal NetPaid { get; set; }
    public string? Notes { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static ExpenseDto FromEntit(Expense model, IReadOnlyDictionary<string, string> names)
    {
        return new ExpenseDto
        {
            Id = model.Id,
            ExpenseTypeId = model.ExpenseTypeId,
            ExpenseTypeName = GetLocalized(model.ExpenseType?.NameEn, model.ExpenseType?.NameAr),
            Amount = model.Amount,
            ExpenseDate = model.ExpenseDate,
            WorkerId = model.WorkerId,
            WorkerName = model.Worker?.Name,
            AdvanceDeducted = model.AdvanceDeducted,
            NetPaid = model.Amount - model.AdvanceDeducted,
            Notes = model.Notes,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
