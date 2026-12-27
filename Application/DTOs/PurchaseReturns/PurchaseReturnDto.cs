using Application.DTOs.PurchaseInvoices;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.PurchaseReturns;

public class PurchaseReturnDto
{
    public int Id { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? PurchaseInvoiceId { get; set; }
    public DateOnly? PurchaseInvoiceDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public decimal Total { get; set; }
    public decimal RefundAmount { get; set; }
    public PaymentMethod? RefundMethod { get; set; }
    public string? Notes { get; set; }
    public List<PurchaseLineDto> Items { get; set; } = [];
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static PurchaseReturnDto FromEntit(PurchaseReturn model, IReadOnlyDictionary<string, string> names)
    {
        return new PurchaseReturnDto
        {
            Id = model.Id,
            SupplierId = model.SupplierId,
            SupplierName = model.Supplier?.Name,
            PurchaseInvoiceId = model.PurchaseInvoiceId,
            PurchaseInvoiceDate = model.PurchaseInvoice?.InvoiceDate,
            ReturnDate = model.ReturnDate,
            Total = model.Total,
            RefundAmount = model.RefundAmount,
            RefundMethod = model.RefundMethod,
            Notes = model.Notes,
            Items = [.. model.Items.OrderBy(x => x.Id).Select(PurchaseLineDto.FromEntit)],
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
