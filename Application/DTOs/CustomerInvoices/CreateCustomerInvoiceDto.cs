using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CustomerInvoices;

public class CreateCustomerInvoiceDto
{
    // null = today
    public DateOnly? InvoiceDate { get; set; }

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? CustomerName { get; set; }

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal DiscountAmount { get; set; }

    public List<CreateCustomerLineDto> Items { get; set; } = [];
}

// Send ProductId for a product, or OfferId for a bundle.
// Send Quantity, or Amount for something sold by weight ("30 EGP of cocoa").
public class CreateCustomerLineDto
{
    public int? ProductId { get; set; }
    public int? ProductPackId { get; set; }
    public int? OfferId { get; set; }

    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal? Quantity { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal? Amount { get; set; }

    // A price typed by hand for the chosen unit; null = the server picks the best price
    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal? ManualUnitPrice { get; set; }
}
