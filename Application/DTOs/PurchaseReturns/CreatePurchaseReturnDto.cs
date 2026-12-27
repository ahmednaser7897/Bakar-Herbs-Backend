using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Application.DTOs.PurchaseInvoices;
using Domain.Enums;

namespace Application.DTOs.PurchaseReturns;

public class CreatePurchaseReturnDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    // Needed when the return isn't linked to an invoice
    public int? SupplierId { get; set; }
    public int? PurchaseInvoiceId { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? ReturnDate { get; set; }

    // Money that came back. The rest of the value lowers what we owe
    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal RefundAmount { get; set; }
    public PaymentMethod? RefundMethod { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public List<CreatePurchaseLineDto> Items { get; set; } = [];
}
