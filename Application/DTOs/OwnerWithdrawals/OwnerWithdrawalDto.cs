using Domain.Entities;

namespace Application.DTOs.OwnerWithdrawals;

public class OwnerWithdrawalDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateOnly WithdrawalDate { get; set; }
    public string? Notes { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static OwnerWithdrawalDto FromEntit(OwnerWithdrawal model, IReadOnlyDictionary<string, string> names)
    {
        return new OwnerWithdrawalDto
        {
            Id = model.Id,
            Amount = model.Amount,
            WithdrawalDate = model.WithdrawalDate,
            Notes = model.Notes,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
