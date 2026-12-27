using Application.DTOs.Accounts;

namespace Application.InterfacesServices;

public interface IAuthService
{
    Task<LoginResponseDto> Login(LoginRequestDto dto);
    Task<UserDto> GetUser(string userId);
    Task<List<UserDto>> GetUsers();
    // Id and name of everyone, also the stopped ones: old records still show who wrote them
    Task<Dictionary<string, string>> GetUserNames();
    Task<string> CreateUser(CreateUserDto dto, string role);
    Task<bool> UpdateUser(string userId, UpdateUserDto dto);
    Task<bool> SetActive(string userId, bool isActive, string currentUserId);
    // Both close the other sessions of the user
    Task<LoginResponseDto> ChangePassword(string userId, ChangePasswordDto dto);
    Task<bool> ResetPassword(ResetPasswordDto dto);
    Task<bool> SendOtp(string phone);
    Task<bool> VerifyOtp(string phone, string code);
}
