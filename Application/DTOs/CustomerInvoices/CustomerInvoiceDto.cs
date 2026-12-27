using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.CustomerInvoices;

public class CustomerInvoiceDto
{
    public int Id { get; set; }
    public int InvoiceNumber { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    // Only a warning, saving is still allowed. Always false for a saved invoice
    public bool IsBelowCost { get; set; }
    public List<CustomerLineDto> Items { get; set; } = [];
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static CustomerInvoiceDto FromEntit(CustomerInvoice model, IReadOnlyDictionary<string, string> names)
    {
        return new CustomerInvoiceDto
        {
            Id = model.Id,
            InvoiceNumber = model.InvoiceNumber,
            InvoiceDate = model.InvoiceDate,
            CustomerName = model.CustomerName,
            Subtotal = model.Subtotal,
            DiscountAmount = model.DiscountAmount,
            Total = model.Total,
            Items = [.. model.Items.OrderBy(x => x.Id).Select(x => CustomerLineDto.FromEntit(x))],
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}

public class CustomerLineDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public int? OfferId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public PriceType PriceType { get; set; }
    public decimal LineTotal { get; set; }
    public bool IsBelowCost { get; set; }

    public static CustomerLineDto FromEntit(CustomerInvoiceItem model, bool isBelowCost = false)
    {
        return new CustomerLineDto
        {
            Id = model.Id,
            ProductId = model.ProductId,
            OfferId = model.OfferId,
            ItemName = model.ItemName,
            UnitName = model.UnitName,
            Quantity = model.Quantity,
            BaseQuantity = model.BaseQuantity,
            UnitPrice = model.UnitPrice,
            PriceType = model.PriceType,
            LineTotal = model.LineTotal,
            IsBelowCost = isBelowCost,
        };
    }
}
