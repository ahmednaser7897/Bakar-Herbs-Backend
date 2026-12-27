using Application.DTOs.Reports;
using Domain.Entities;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.PurchaseInvoices;

public class PurchaseInvoiceDto
{
    public int Id { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public DateOnly InvoiceDate { get; set; }
    // The first products, for the orders table: "سكر، دقيق"
    public string Summary { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ReturnedAmount { get; set; }
    public decimal RefundedAmount { get; set; }
    public decimal Remaining { get; set; }
    public bool IsOpeningBalance { get; set; }
    public string? Notes { get; set; }
    public List<PurchaseLineDto> Items { get; set; } = [];
    public List<string> ImageUrls { get; set; } = [];
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static PurchaseInvoiceDto FromEntit(PurchaseInvoice model, IReadOnlyDictionary<string, string> names, InvoiceTotals? totals)
    {
        return new PurchaseInvoiceDto
        {
            Id = model.Id,
            SupplierId = model.SupplierId,
            SupplierName = model.Supplier?.Name,
            InvoiceDate = model.InvoiceDate,
            Summary = string.Join("، ", model.Items.Select(x => GetLocalized(x.Product?.NameEn, x.Product?.NameAr)).Distinct().Take(3)),
            DiscountAmount = model.DiscountAmount,
            Total = model.Total,
            PaidAmount = totals?.Paid ?? 0,
            ReturnedAmount = totals?.Returned ?? 0,
            RefundedAmount = totals?.Refunded ?? 0,
            Remaining = model.Total - (totals?.Paid ?? 0) - ((totals?.Returned ?? 0) - (totals?.Refunded ?? 0)),
            IsOpeningBalance = model.IsOpeningBalance,
            Notes = model.Notes,
            Items = [.. model.Items.OrderBy(x => x.Id).Select(PurchaseLineDto.FromEntit)],
            ImageUrls = [.. model.Images.OrderBy(x => x.Id).Select(x => x.Url)],
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}

public class PurchaseLineDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int? ProductPackId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal BaseQuantity { get; set; }
    // Cost of one base unit; null in returns
    public decimal? BaseUnitCost { get; set; }
    public decimal LineTotal { get; set; }
    public DateOnly? ExpiryDate { get; set; }

    public static PurchaseLineDto FromEntit(PurchaseInvoiceItem model)
    {
        return new PurchaseLineDto
        {
            Id = model.Id,
            ProductId = model.ProductId,
            ProductName = GetLocalized(model.Product?.NameEn, model.Product?.NameAr),
            ProductPackId = model.ProductPackId,
            UnitName = model.UnitName,
            Quantity = model.Quantity,
            UnitPrice = model.UnitPrice,
            BaseQuantity = model.BaseQuantity,
            BaseUnitCost = model.BaseUnitCost,
            LineTotal = model.LineTotal,
            ExpiryDate = model.ExpiryDate,
        };
    }

    public static PurchaseLineDto FromEntit(PurchaseReturnItem model)
    {
        return new PurchaseLineDto
        {
            Id = model.Id,
            ProductId = model.ProductId,
            ProductName = GetLocalized(model.Product?.NameEn, model.Product?.NameAr),
            ProductPackId = model.ProductPackId,
            UnitName = model.UnitName,
            Quantity = model.Quantity,
            UnitPrice = model.UnitPrice,
            BaseQuantity = model.BaseQuantity,
            LineTotal = model.LineTotal,
        };
    }
}

public class SavePurchaseResultDto
{
    public int Id { get; set; }
    // Products that became more expensive, so their selling price needs a look
    public List<CostAlertDto> CostAlerts { get; set; } = [];
}

public class CostAlertDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal OldCost { get; set; }
    public decimal NewCost { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal? WholesalePrice { get; set; }
}
