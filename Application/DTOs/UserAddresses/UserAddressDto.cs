using Domain.Entities;

namespace Application.DTOs.UserAddresses;

public class UserAddressDto
{
    public int Id { get; set; }
    public string? Label { get; set; }
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Area { get; set; }
    public string? Description { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Phone { get; set; }
    public bool IsDefault { get; set; }

    public static UserAddressDto FromEntit(UserAddress model)
    {
        return new UserAddressDto
        {
            Id = model.Id,
            Label = model.Label,
            Country = model.Country,
            City = model.City,
            Area = model.Area,
            Description = model.Description,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            Phone = model.Phone,
            IsDefault = model.IsDefault,
        };
    }
}
