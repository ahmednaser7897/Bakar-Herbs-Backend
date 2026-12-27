namespace Application.DTOs.Accounts;

public class LoginResponseDto
{
    public required UserDto User { get; set; }
    public required TokenResponseDto TokenResponse { get; set; }
}
