using Domain.Abstraction;

namespace Domain.Entities;

// A user may have many addresses, and one of them is the default
public class UserAddress : IEntity
{
    // UserAddress must have a User
    public required string UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    // Home, work...
    public string? Label { get; set; }
    public required string Country { get; set; }
    public required string City { get; set; }
    public string? Area { get; set; }
    // Street, building, floor, landmark
    public string? Description { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    // Who answers at this address, when it isn't the user
    public string? Phone { get; set; }
    public bool IsDefault { get; set; }
}
