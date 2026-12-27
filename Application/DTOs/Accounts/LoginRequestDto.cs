using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Accounts;

public class LoginRequestDto
{
    [Required(ErrorMessage = "The phone number is required")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required")]
    public string Password { get; set; } = string.Empty;
}
