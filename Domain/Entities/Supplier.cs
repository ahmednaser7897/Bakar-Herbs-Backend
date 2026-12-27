using Domain.Abstraction;

namespace Domain.Entities;

public class Supplier : IEntity
{
    public required string Name { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    // Filled by SQL Server from the names, see ArabicSearch
    public string SearchName { get; private set; } = string.Empty;
}
