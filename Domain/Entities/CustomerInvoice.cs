using Domain.Abstraction;

namespace Domain.Entities;

// For printing only: it isn't added to the sales of the day
public class CustomerInvoice : IEntity
{
    public int InvoiceNumber { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public ICollection<CustomerInvoiceItem> Items { get; set; } = [];
}
