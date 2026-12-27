using Domain.Entities;

namespace Application.DTOs.DailySales;

public class DailySaleDto
{
    public int Id { get; set; }
    public DateOnly SaleDate { get; set; }
    public decimal CashAmount { get; set; }
    public decimal WalletAmount { get; set; }
    public decimal InstapayAmount { get; set; }
    public decimal Total { get; set; }
    public string? Notes { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static DailySaleDto FromEntit(DailySale model, IReadOnlyDictionary<string, string> names)
    {
        return new DailySaleDto
        {
            Id = model.Id,
            SaleDate = model.SaleDate,
            CashAmount = model.CashAmount,
            WalletAmount = model.WalletAmount,
            InstapayAmount = model.InstapayAmount,
            Total = model.CashAmount + model.WalletAmount + model.InstapayAmount,
            Notes = model.Notes,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
