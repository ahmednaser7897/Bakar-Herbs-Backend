using Application.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Accounts;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? ImageUrl { get; set; }
    public Gender? Gender { get; set; }
    public DateOnly? BirthDate { get; set; }
    // Counted from the birth date
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public bool IsActive { get; set; }
    public IEnumerable<string> Roles { get; set; } = [];

    public static UserDto FromEntit(ApplicationUser user, IEnumerable<string> roles)
    {
        return new UserDto()
        {
            Id = user.Id,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber ?? "",
            Email = user.Email,
            ImageUrl = user.ImageUrl,
            Gender = user.Gender,
            BirthDate = user.BirthDate,
            Age = GetAge(user.BirthDate, ShopClock.Today),
            Bio = user.Bio,
            LastLoginAt = user.LastLoginAt,
            IsActive = user.IsActive,
            Roles = roles,
        };
    }

    // The difference between the years, minus one before this year's birthday
    public static int? GetAge(DateOnly? birthDate, DateOnly today)
    {
        if (birthDate == null) return null;
        var age = today.Year - birthDate.Value.Year;
        return birthDate.Value.AddYears(age) > today ? age - 1 : age;
    }
}
