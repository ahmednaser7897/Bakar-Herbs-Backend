using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Accounts;

public class ChangePasswordDto
{
    [Required(ErrorMessage = "The password is required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required")]
    [MinLength(8, ErrorMessage = "The password must be 8 characters at least, with a letter and a number")]
    public string NewPassword { get; set; } = string.Empty;
}
