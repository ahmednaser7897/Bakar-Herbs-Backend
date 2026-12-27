using Domain.Abstraction;

namespace Domain.Entities;

public class Category : IEntity
{
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    // Filled by SQL Server from the names, see ArabicSearch
    public string SearchName { get; private set; } = string.Empty;
}
