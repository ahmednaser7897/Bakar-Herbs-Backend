using System.ComponentModel.DataAnnotations;
using Domain.AppConstants;

namespace Application.DTOs.Accounts;

public class VerifyOtpDto
{
    [Required(ErrorMessage = "The phone number is required")]
    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Write the code")]
    public string Code { get; set; } = string.Empty;
}
