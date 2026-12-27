using Domain.Abstraction;

namespace Domain.Entities;

// One row: what is printed on the invoice and the alert settings
public class ShopSetting : IEntity
{
    public required string ShopName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public int ExpiryAlertDays { get; set; } = 30;
}
