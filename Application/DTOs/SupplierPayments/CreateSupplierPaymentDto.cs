using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.SupplierPayments;

public class CreateSupplierPaymentDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    public int? SupplierId { get; set; }

    public int? PurchaseInvoiceId { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal Amount { get; set; }

    public PaymentMethod Method { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? PaidAt { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Details { get; set; }

    public SupplierPayment ToEntit()
    {
        return new SupplierPayment
        {
            Id = Id,
            SupplierId = SupplierId,
            PurchaseInvoiceId = PurchaseInvoiceId,
            Amount = Amount,
            Method = Method,
            PaidAt = PaidAt!.Value,
            Details = Details,
        };
    }
}
