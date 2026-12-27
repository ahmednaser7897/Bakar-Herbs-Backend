using Domain.Abstraction;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

// The phone number is the login name, so UserName and PhoneNumber always hold the same value
public class ApplicationUser : IdentityUser, IAuditableEntity, ISoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    // A stopped account keeps its history but can't log in
    public bool IsActive { get; set; } = true;
    // Relationships
    public List<RefreshToken> RefreshTokens { get; set; } = [];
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
