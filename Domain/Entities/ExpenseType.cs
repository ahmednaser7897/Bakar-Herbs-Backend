using Domain.Abstraction;

namespace Domain.Entities;

public class ExpenseType : IEntity
{
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
}
