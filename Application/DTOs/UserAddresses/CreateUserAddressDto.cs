using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.AppConstants;
using Domain.Entities;

namespace Application.DTOs.UserAddresses;

public class CreateUserAddressDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [StringLength(100, ErrorMessage = "The text is too long")]
    public string? Label { get; set; }

    [Required(ErrorMessage = "The country is required")]
    [StringLength(100, ErrorMessage = "The text is too long")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "The city is required")]
    [StringLength(100, ErrorMessage = "The text is too long")]
    public string City { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "The text is too long")]
    public string? Area { get; set; }

    [StringLength(500, ErrorMessage = "The text is too long")]
    public string? Description { get; set; }

    [Range(-90, 90, ErrorMessage = "The location is not correct")]
    public decimal? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "The location is not correct")]
    public decimal? Longitude { get; set; }

    [RegularExpression(MyAppConstants.PhonePattern, ErrorMessage = "Write a valid Egyptian mobile number, such as 01012345678")]
    public string? Phone { get; set; }

    public bool IsDefault { get; set; }

    public UserAddress ToEntit(string userId)
    {
        return new UserAddress
        {
            Id = Id,
            UserId = userId,
            Label = Clean(Label),
            Country = Country.Trim(),
            City = City.Trim(),
            Area = Clean(Area),
            Description = Clean(Description),
            // A phone sends more digits than the column holds
            Latitude = Latitude is decimal latitude ? Math.Round(latitude, 6) : null,
            Longitude = Longitude is decimal longitude ? Math.Round(longitude, 6) : null,
            Phone = Clean(Phone),
            IsDefault = IsDefault,
        };
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
