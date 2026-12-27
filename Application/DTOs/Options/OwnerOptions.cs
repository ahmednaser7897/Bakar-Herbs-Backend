namespace Application.DTOs.Options;

// The first account of the system, created by IdentityRolesSeeder.
// Keep the values in user secrets or environment variables, not in appsettings.
public class OwnerOptions
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Password { get; set; }
}
