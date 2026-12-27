using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Application.DTOs.ShopSettings;

// One class for reading and saving
public class ShopSettingDto
{
    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string ShopName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "The text is too long")]
    public string? Phone { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Address { get; set; }

    // How many days before the expiry date the alert starts
    [Range(1, 365, ErrorMessage = "The days must be between 1 and 365")]
    public int ExpiryAlertDays { get; set; } = 30;

    public static ShopSettingDto FromEntit(ShopSetting model)
    {
        return new ShopSettingDto
        {
            ShopName = model.ShopName,
            Phone = model.Phone,
            Address = model.Address,
            ExpiryAlertDays = model.ExpiryAlertDays,
        };
    }
}
