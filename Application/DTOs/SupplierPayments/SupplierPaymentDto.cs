using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.SupplierPayments;

public class SupplierPaymentDto
{
    public int Id { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? PurchaseInvoiceId { get; set; }
    public DateOnly? PurchaseInvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateOnly PaidAt { get; set; }
    public string? Details { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static SupplierPaymentDto FromEntit(SupplierPayment model, IReadOnlyDictionary<string, string> names)
    {
        return new SupplierPaymentDto
        {
            Id = model.Id,
            SupplierId = model.SupplierId,
            SupplierName = model.Supplier?.Name,
            PurchaseInvoiceId = model.PurchaseInvoiceId,
            PurchaseInvoiceDate = model.PurchaseInvoice?.InvoiceDate,
            Amount = model.Amount,
            Method = model.Method,
            PaidAt = model.PaidAt,
            Details = model.Details,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
