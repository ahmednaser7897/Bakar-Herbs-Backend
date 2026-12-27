using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Workers;

public class CreateWorkerDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal? Salary { get; set; }

    public bool IsActive { get; set; } = true;

    public Worker ToEntit()
    {
        return new Worker
        {
            Id = Id,
            Name = Name.Trim(),
            Salary = Salary,
            IsActive = IsActive,
        };
    }
}
