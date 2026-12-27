using Domain.Abstraction;

namespace Domain.Entities;

public class Worker : IEntity
{
    public required string Name { get; set; }
    public decimal? Salary { get; set; }
    public bool IsActive { get; set; } = true;
    // Filled by SQL Server from the names, see ArabicSearch
    public string SearchName { get; private set; } = string.Empty;
}
