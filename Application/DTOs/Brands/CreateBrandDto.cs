using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Brands;

public class CreateBrandDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? NameEn { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Description { get; set; }

    [StringLength(500, ErrorMessage = "The text is too long")]
    public string? ImageUrl { get; set; }

    public Brand ToEntit()
    {
        return new Brand
        {
            Id = Id,
            NameAr = NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(NameEn) ? null : NameEn.Trim(),
            Description = Description,
            ImageUrl = ImageUrl,
        };
    }
}
