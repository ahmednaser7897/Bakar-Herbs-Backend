using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Accounts;

public class ReCreateTokenRequestDto
{
    [Required(ErrorMessage = "Your session has ended. Log in again")]
    public string RefreshToken { get; set; } = string.Empty;
}
