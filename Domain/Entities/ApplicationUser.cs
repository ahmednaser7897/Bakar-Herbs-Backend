using Domain.Abstraction;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

// The phone number is the login name, so UserName and PhoneNumber always hold the same value
public class ApplicationUser : IdentityUser, IAuditableEntity, ISoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public Gender? Gender { get; set; }
    // The date, not the age: a saved age is wrong after the next birthday
    public DateOnly? BirthDate { get; set; }
    public string? Bio { get; set; }
    // Written at each login, and when the app renews its token, because a phone stays logged in for weeks
    public DateTimeOffset? LastLoginAt { get; set; }
    // A stopped account keeps its history but can't log in
    public bool IsActive { get; set; } = true;
    // Relationships
    public List<RefreshToken> RefreshTokens { get; set; } = [];
    public List<UserAddress> Addresses { get; set; } = [];
    // Audit properties
    public DateTimeOffset? CreatedAt { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedByUserId { get; set; }
    // Soft-delete properties
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public string? DeletedByUserId { get; set; }
}
