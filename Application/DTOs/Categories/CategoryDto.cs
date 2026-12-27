using Domain.Entities;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Categories;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public static CategoryDto FromEntit(Category model)
    {
        return new CategoryDto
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
