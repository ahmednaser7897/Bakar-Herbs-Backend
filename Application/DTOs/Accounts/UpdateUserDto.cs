using System.ComponentModel.DataAnnotations;
using Domain.AppConstants;

namespace Application.DTOs.Accounts;

public class UpdateUserDto
{
    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "The phone number is required")]
    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "The text is too long")]
    public string? ImageUrl { get; set; }
}
