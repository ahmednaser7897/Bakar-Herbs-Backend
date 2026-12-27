using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.ExpenseTypes;

public class CreateExpenseTypeDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? NameEn { get; set; }

    public ExpenseType ToEntit()
    {
        return new ExpenseType
        {
            Id = Id,
            NameAr = NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(NameEn) ? null : NameEn.Trim(),
        };
    }
}
