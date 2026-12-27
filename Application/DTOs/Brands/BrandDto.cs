using Domain.Entities;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Brands;

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public static BrandDto FromEntit(Brand model)
    {
        return new BrandDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            NameAr = model.NameAr,
            NameEn = model.NameEn,
            Description = model.Description,
            ImageUrl = model.ImageUrl,
        };
    }
}
