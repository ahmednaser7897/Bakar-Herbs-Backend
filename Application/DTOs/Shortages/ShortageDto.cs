using Domain.Entities;
using Domain.Enums;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Shortages;

public class ShortageDto
{
    public int Id { get; set; }
    public ShortageType Type { get; set; }
    public int? ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ItemName { get; set; }
    public decimal? Quantity { get; set; }
    public int? UnitId { get; set; }
    public string? UnitName { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string? Notes { get; set; }
    public int? ResolvedByInvoiceId { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }

    public static ShortageDto FromEntit(Shortage model, IReadOnlyDictionary<string, string> names)
    {
        return new ShortageDto
        {
            Id = model.Id,
            Type = model.Type,
            ProductId = model.ProductId,
            Name = model.Product != null ? GetLocalized(model.Product.NameEn, model.Product.NameAr) : model.ItemName ?? "",
            ItemName = model.ItemName,
            Quantity = model.Quantity,
            UnitId = model.UnitId,
            UnitName = model.Unit != null ? GetLocalized(model.Unit.NameEn, model.Unit.NameAr) : model.Product?.BaseUnit != null ? GetLocalized(model.Product.BaseUnit.NameEn, model.Product.BaseUnit.NameAr) : null,
            SupplierId = model.SupplierId,
            SupplierName = model.Supplier?.Name,
            Notes = model.Notes,
            ResolvedByInvoiceId = model.ResolvedByInvoiceId,
            ResolvedAt = model.ResolvedAt,
            CreatedByName = names.GetValueOrDefault(model.CreatedByUserId ?? ""),
            CreatedAt = model.CreatedAt,
        };
    }
}
