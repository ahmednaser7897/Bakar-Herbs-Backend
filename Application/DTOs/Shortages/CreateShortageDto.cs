using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Shortages;

public class CreateShortageDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    public ShortageType Type { get; set; }

    public int? ProductId { get; set; }

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? ItemName { get; set; }

    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal? Quantity { get; set; }

    public int? UnitId { get; set; }

    public int? SupplierId { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public Shortage ToEntit()
    {
        return new Shortage
        {
            Id = Id,
            Type = Type,
            ProductId = ProductId,
            ItemName = ItemName,
            Quantity = Quantity,
            UnitId = UnitId,
            SupplierId = SupplierId,
            Notes = Notes,
        };
    }
}
