using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Accounts;

// An admin adds another admin. There is no open registration
public class CreateUserDto : UserInfoDto
{
    [Required(ErrorMessage = "The password is required")]
    [MinLength(8, ErrorMessage = "The password must be 8 characters at least, with a letter and a number")]
    public string Password { get; set; } = string.Empty;
}
