using System.Security.Cryptography;
using Application.DTOs.Accounts;
using Application.DTOs.Options;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.OtpCodes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Application.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IPasswordHasher<ApplicationUser> hasher,
    IJwtService jwtService,
    IOtpSender otpSender,
    IOptions<OtpOptions> otpOptions,
    IUnitOfWork unitOfWork) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IPasswordHasher<ApplicationUser> _hasher = hasher;
    private readonly IJwtService _jwtService = jwtService;
    private readonly IOtpSender _otpSender = otpSender;
    private readonly OtpOptions _otpOptions = otpOptions.Value;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<LoginResponseDto> Login(LoginRequestDto dto)
    {
        //the phone number is the user name
        var user = await _userManager.FindByNameAsync(dto.Phone.Trim());
        if (user == null || user.IsDeleted)
        {
            throw new BadRequestException("Invalid phone number or password");
        }
        //Lockout: after 5 wrong passwords the account waits 5 minutes, so nobody can keep guessing
        if (await _userManager.IsLockedOutAsync(user))
        {
            throw new BadRequestException("Too many wrong attempts. Try again after 5 minutes");
        }
        if (!await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            await _userManager.AccessFailedAsync(user);
            throw new BadRequestException("Invalid phone number or password");
        }
        //checked after the password, so a stranger can't learn which accounts are stopped
        if (!user.IsActive)
        {
            throw new BadRequestException("This account is stopped");
        }
        await _userManager.ResetAccessFailedCountAsync(user);
        return await CreateSession(user);
    }

    public async Task<UserDto> GetUser(string userId)
    {
        var user = await FindUser(userId);
        return UserDto.FromEntit(user, await _userManager.GetRolesAsync(user));
    }

    public async Task<List<UserDto>> GetUsers()
    {
        var users = await _userManager.Users.Where(x => !x.IsDeleted).OrderBy(x => x.CreatedAt).ToListAsync();
        var result = new List<UserDto>();
        foreach (var user in users) result.Add(UserDto.FromEntit(user, await _userManager.GetRolesAsync(user)));
        return result;
    }

    public async Task<Dictionary<string, string>> GetUserNames()
    {
        return await _userManager.Users.Select(x => new { x.Id, x.Name }).ToDictionaryAsync(x => x.Id, x => x.Name);
    }

    public async Task<string> CreateUser(CreateUserDto dto, string role)
    {
        await CheckPhoneIsFree(dto.Phone, exceptUserId: null);
        await CheckEmailIsFree(dto.Email, exceptUserId: null);
        CheckBirthDate(dto.BirthDate);
        var user = new ApplicationUser();
        dto.ApplyTo(user);
        EnsureSucceeded(await _userManager.CreateAsync(user, dto.Password));
        EnsureSucceeded(await _userManager.AddToRoleAsync(user, role));
        return user.Id;
    }

    public async Task<bool> UpdateUser(string userId, UpdateUserDto dto)
    {
        var user = await FindUser(userId);
        await CheckPhoneIsFree(dto.Phone, exceptUserId: userId);
        await CheckEmailIsFree(dto.Email, exceptUserId: userId);
        CheckBirthDate(dto.BirthDate);
        dto.ApplyTo(user);
        EnsureSucceeded(await _userManager.UpdateAsync(user));
        return true;
    }

    public async Task<bool> SetActive(string userId, bool isActive, string currentUserId)
    {
        var user = await FindUser(userId);
        if (!isActive && userId == currentUserId) throw new BadRequestException("You can't stop your own account");
        if (!isActive && await _userManager.IsInRoleAsync(user, UserRoles.Owner)) throw new BadRequestException("The owner's account can't be stopped");
        user.IsActive = isActive;
        EnsureSucceeded(await _userManager.UpdateAsync(user));
        if (!isActive) await _jwtService.ReVokeAll(user);
        return true;
    }

    public async Task<LoginResponseDto> ChangePassword(string userId, ChangePasswordDto dto)
    {
        var user = await FindUser(userId);
        if (!await _userManager.CheckPasswordAsync(user, dto.CurrentPassword)) throw new BadRequestException("The current password is wrong");
        EnsureSucceeded(await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword));
        await _jwtService.ReVokeAll(user);
        //the old tokens stop working, so this device gets new ones
        return await CreateSession(user);
    }

    public async Task<bool> SendOtp(string phone)
    {
        var user = await _userManager.FindByNameAsync(phone);
        //the answer is the same for an unknown number, so nobody can search for the admins' phones
        if (user == null || user.IsDeleted || !user.IsActive) return true;
        var code = _otpOptions.UseFixedCode ? _otpOptions.FixedCode : RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        if (!_otpOptions.UseFixedCode) await _otpSender.Send(phone, code);
        await _unitOfWork.GetRepository<OtpCode>().Add(new OtpCode
        {
            UserId = user.Id,
            CodeHash = _hasher.HashPassword(user, code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_otpOptions.LifeTimeMinutes),
        });
        await _unitOfWork.Complete();
        return true;
    }

    public async Task<bool> VerifyOtp(string phone, string code)
    {
        await CheckOtp(phone, code);
        return true;
    }

    public async Task<bool> ResetPassword(ResetPasswordDto dto)
    {
        var (user, otp) = await CheckOtp(dto.Phone, dto.Code);
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        EnsureSucceeded(await _userManager.ResetPasswordAsync(user, token, dto.NewPassword));
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _jwtService.ReVokeAll(user);
        otp.UsedAt = DateTime.UtcNow;
        await _unitOfWork.GetRepository<OtpCode>().Update(otp);
        await _unitOfWork.Complete();
        return true;
    }

    private async Task<(ApplicationUser, OtpCode)> CheckOtp(string phone, string code)
    {
        const string message = "The code is wrong or expired";
        var user = await _userManager.FindByNameAsync(phone);
        if (user == null || user.IsDeleted || !user.IsActive) throw new BadRequestException(message);
        var repository = _unitOfWork.GetRepository<OtpCode>();
        var otp = (await repository.GetAllWithSpec(new GetLastOtpSpec(user.Id))).FirstOrDefault();
        if (otp == null || otp.ExpiresAt < DateTime.UtcNow || otp.Attempts >= _otpOptions.MaxAttempts) throw new BadRequestException(message);
        if (_hasher.VerifyHashedPassword(user, otp.CodeHash, code.Trim()) == PasswordVerificationResult.Failed)
        {
            otp.Attempts++;
            await repository.Update(otp);
            await _unitOfWork.Complete();
            throw new BadRequestException(message);
        }
        return (user, otp);
    }

    private async Task<LoginResponseDto> CreateSession(ApplicationUser user)
    {
        //first, because it also writes the last login
        var token = await _jwtService.GenerateJwtToken(user);
        return new LoginResponseDto
        {
            User = UserDto.FromEntit(user, await _userManager.GetRolesAsync(user)),
            TokenResponse = token,
        };
    }

    private async Task<ApplicationUser> FindUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user == null || user.IsDeleted ? throw new NotFoundException(resourceName: "User", id: userId) : user;
    }

    private async Task CheckPhoneIsFree(string phone, string? exceptUserId)
    {
        if (await _userManager.Users.AnyAsync(x => x.PhoneNumber == phone && x.Id != exceptUserId))
            throw new ConflictException("Phone number already exists");
    }

    private async Task CheckEmailIsFree(string? email, string? exceptUserId)
    {
        //the normalized email is in capitals, so A@x.com and a@x.com are the same
        var normalized = _userManager.NormalizeEmail(email?.Trim());
        if (string.IsNullOrEmpty(normalized)) return;
        if (await _userManager.Users.AnyAsync(x => x.NormalizedEmail == normalized && x.Id != exceptUserId))
            throw new ConflictException("Email already exists");
    }

    private static void CheckBirthDate(DateOnly? birthDate)
    {
        if (birthDate > ShopClock.Today || birthDate?.Year < 1900) throw new BadRequestException("The birth date is not correct");
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded) return;
        //the only rule a user can break here is the password one
        throw new BadRequestException(result.Errors.Any(x => x.Code.StartsWith("Password"))
            ? "The password must be 8 characters at least, with a letter and a number"
            : string.Join(", ", result.Errors.Select(x => x.Description)));
    }
}
