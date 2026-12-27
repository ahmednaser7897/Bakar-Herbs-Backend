using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Enums;

namespace Application.DTOs.PurchaseInvoices;

public class CreatePurchaseInvoiceDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    // Needed when something is left to pay
    public int? SupplierId { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? InvoiceDate { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal DiscountAmount { get; set; }

    // Old debt from before the app: no products, only OpeningTotal
    public bool IsOpeningBalance { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal OpeningTotal { get; set; }

    // Paid with the invoice. Used only when creating; later payments use SupplierPayment
    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal PaidAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public List<CreatePurchaseLineDto> Items { get; set; } = [];
    public List<string> ImageUrls { get; set; } = [];
}

// A line of a purchase invoice or of a return
public class CreatePurchaseLineDto
{
    public int ProductId { get; set; }
    // null = the quantity and the price are for the base unit
    public int? ProductPackId { get; set; }

    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal Quantity { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal UnitPrice { get; set; }

    // Not used in returns
    public DateOnly? ExpiryDate { get; set; }
}
