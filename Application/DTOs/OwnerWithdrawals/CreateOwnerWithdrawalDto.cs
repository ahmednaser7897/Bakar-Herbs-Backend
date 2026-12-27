using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.OwnerWithdrawals;

public class CreateOwnerWithdrawalDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? WithdrawalDate { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public OwnerWithdrawal ToEntit()
    {
        return new OwnerWithdrawal
        {
            Id = Id,
            Amount = Amount,
            WithdrawalDate = WithdrawalDate!.Value,
            Notes = Notes,
        };
    }
}
