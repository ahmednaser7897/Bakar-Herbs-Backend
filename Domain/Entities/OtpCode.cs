using Domain.Abstraction;

namespace Domain.Entities;

// Forgot-password codes. Only the hash is stored
public class OtpCode : IEntity
{
    // OtpCode must have a User
    public required string UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public required string CodeHash { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public int Attempts { get; set; }
}
