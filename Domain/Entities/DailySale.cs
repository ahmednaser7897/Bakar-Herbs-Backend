using Domain.Abstraction;

namespace Domain.Entities;

// One row per day
public class DailySale : IEntity
{
    public DateOnly SaleDate { get; set; }
    public decimal CashAmount { get; set; }
    public decimal WalletAmount { get; set; }
    public decimal InstapayAmount { get; set; }
    public string? Notes { get; set; }
}
