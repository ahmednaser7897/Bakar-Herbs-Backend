using Domain.Abstraction;

namespace Domain.Entities;

public class ProductImage : IEntity
{
    // ProductImage must have a Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public required string Url { get; set; }
    public int SortOrder { get; set; }
}
