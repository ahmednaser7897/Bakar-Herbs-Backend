using System.ComponentModel.DataAnnotations;
using Domain.AppConstants;

namespace Application.DTOs.Accounts;

public class ResetPasswordDto
{
    [Required(ErrorMessage = "The phone number is required")]
    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Write the code")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required")]
    [MinLength(8, ErrorMessage = "The password must be 8 characters at least, with a letter and a number")]
    public string NewPassword { get; set; } = string.Empty;
}
