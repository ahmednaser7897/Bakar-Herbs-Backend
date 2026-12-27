using Domain.Entities;

namespace Application.DTOs.Accounts;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public IEnumerable<string> Roles { get; set; } = [];

    public static UserDto FromEntit(ApplicationUser user, IEnumerable<string> roles)
    {
        return new UserDto()
        {
            Id = user.Id,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber ?? "",
            ImageUrl = user.ImageUrl,
            IsActive = user.IsActive,
            Roles = roles,
        };
    }
}
