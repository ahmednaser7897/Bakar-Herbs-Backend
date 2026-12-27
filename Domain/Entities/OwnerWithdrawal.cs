using Domain.Abstraction;

namespace Domain.Entities;

// Money the owner takes. It never lowers the profit
public class OwnerWithdrawal : IEntity
{
    public decimal Amount { get; set; }
    public DateOnly WithdrawalDate { get; set; }
    public string? Notes { get; set; }
}
