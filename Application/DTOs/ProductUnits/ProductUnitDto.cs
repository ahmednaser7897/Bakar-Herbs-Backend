using Domain.Entities;
using Domain.Enums;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.ProductUnits;

public class ProductUnitDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public UnitType Type { get; set; }

    public static ProductUnitDto FromEntit(ProductUnit model)
    {
        return new ProductUnitDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            NameAr = model.NameAr,
            NameEn = model.NameEn,
            Type = model.Type,
        };
    }
}
