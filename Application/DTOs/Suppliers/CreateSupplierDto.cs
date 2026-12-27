using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Suppliers;

public class CreateSupplierDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "The text is too long")]
    public string? Phone { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Notes { get; set; }

    public Supplier ToEntit()
    {
        return new Supplier
        {
            Id = Id,
            Name = Name.Trim(),
            Phone = Phone,
            Notes = Notes,
        };
    }
}
