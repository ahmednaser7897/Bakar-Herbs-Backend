using System.ComponentModel.DataAnnotations;
using Domain.AppConstants;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Accounts;

// What every user has, shared by adding a user and editing one
public abstract class UserInfoDto
{
    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "The phone number is required")]
    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Write a valid email")]
    [StringLength(255, ErrorMessage = "The text is too long")]
    public string? Email { get; set; }

    // The path that api/Upload gave back
    [StringLength(500, ErrorMessage = "The text is too long")]
    public string? ImageUrl { get; set; }

    // Without EnumDataType a number that isn't in the enum, such as 7, would be accepted
    [EnumDataType(typeof(Gender), ErrorMessage = "Choose male or female")]
    public Gender? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    [StringLength(500, ErrorMessage = "The text is too long")]
    public string? Bio { get; set; }

    // Fills an existing user, because Identity tracks and saves that object itself
    public void ApplyTo(ApplicationUser user)
    {
        user.Name = Name.Trim();
        user.PhoneNumber = Phone;
        user.UserName = Phone;
        user.Email = Clean(Email);
        user.ImageUrl = Clean(ImageUrl);
        user.Gender = Gender;
        user.BirthDate = BirthDate;
        user.Bio = Clean(Bio);
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
