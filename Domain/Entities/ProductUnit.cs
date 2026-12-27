using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

// Named ProductUnit because MediatR already has a type called Unit
public class ProductUnit : IEntity
{
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
    public UnitType Type { get; set; }
}
