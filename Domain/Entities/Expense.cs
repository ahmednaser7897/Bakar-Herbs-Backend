using Domain.Abstraction;

namespace Domain.Entities;

// A salary is an expense with a worker: Amount 3000 and AdvanceDeducted 500 means the worker gets 2500
public class Expense : IEntity
{
    // Expense must have a ExpenseType
    public int ExpenseTypeId { get; set; }
    public ExpenseType ExpenseType { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    // Expense may have a Worker
    public int? WorkerId { get; set; }
    public Worker? Worker { get; set; }
    public decimal AdvanceDeducted { get; set; }
    public string? Notes { get; set; }
}
