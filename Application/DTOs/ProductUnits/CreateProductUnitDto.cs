using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.ProductUnits;

public class CreateProductUnitDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? NameEn { get; set; }

    public UnitType Type { get; set; }

    public ProductUnit ToEntit()
    {
        return new ProductUnit
        {
            Id = Id,
            NameAr = NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(NameEn) ? null : NameEn.Trim(),
            Type = Type,
        };
    }
}
