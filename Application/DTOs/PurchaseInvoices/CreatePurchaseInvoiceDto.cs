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

    // New selling prices, saved with the invoice. null = leave them as they are. Not used in returns
    public UpdatePricesDto? Prices { get; set; }
}

// null = leave this price as it is
public class UpdatePricesDto
{
    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal? RetailPrice { get; set; }

    // Per base unit, only for a product with no wholesale price on its packs
    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal? WholesalePrice { get; set; }

    public List<UpdatePackPriceDto> Packs { get; set; } = [];
}

public class UpdatePackPriceDto
{
    public int Id { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal WholesalePrice { get; set; }
}
