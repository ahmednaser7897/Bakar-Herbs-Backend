using Application.DTOs.Reports;
using Domain.Entities;

namespace Application.DTOs.Suppliers;

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public decimal InvoicesTotal { get; set; }
    public decimal PaidTotal { get; set; }
    public decimal ReturnsTotal { get; set; }
    public decimal RefundsTotal { get; set; }
    public decimal Remaining { get; set; }

    public static SupplierDto FromEntit(Supplier model, SupplierTotals? totals)
    {
        return new SupplierDto
        {
            Id = model.Id,
            Name = model.Name,
            Phone = model.Phone,
            Notes = model.Notes,
            InvoicesTotal = totals?.InvoicesTotal ?? 0,
            PaidTotal = totals?.PaidTotal ?? 0,
            ReturnsTotal = totals?.ReturnsTotal ?? 0,
            RefundsTotal = totals?.RefundsTotal ?? 0,
            Remaining = totals?.Remaining ?? 0,
        };
    }
}
