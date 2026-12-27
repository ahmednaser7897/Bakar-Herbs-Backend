using System.ComponentModel.DataAnnotations;
using Domain.AppConstants;

namespace Application.DTOs.Accounts;

// An admin adds another admin. There is no open registration
public class CreateUserDto
{
    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "The phone number is required")]
    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required")]
    [MinLength(8, ErrorMessage = "The password must be 8 characters at least, with a letter and a number")]
    public string Password { get; set; } = string.Empty;
}
