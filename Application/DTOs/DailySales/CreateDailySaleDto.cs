using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.DailySales;

public class CreateDailySaleDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? SaleDate { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal CashAmount { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal WalletAmount { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal InstapayAmount { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public DailySale ToEntit()
    {
        return new DailySale
        {
            Id = Id,
            SaleDate = SaleDate!.Value,
            CashAmount = CashAmount,
            WalletAmount = WalletAmount,
            InstapayAmount = InstapayAmount,
            Notes = Notes,
        };
    }
}
