using Domain.Abstraction;

namespace Domain.Entities;

// A pack of the product. Vanilla: small = 12 bags, big = 10 of the small one
public class ProductPack : IEntity
{
    // ProductPack must have a Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    // ProductPack must have a Unit
    public int UnitId { get; set; }
    public ProductUnit Unit { get; set; } = null!;
    // ProductPack may have a SmallerPack
    public int? SmallerPackId { get; set; }
    public ProductPack? SmallerPack { get; set; }
    public decimal QtyOfSmaller { get; set; }
    // Price of the whole pack for wholesale; null = it has no price of its own
    public decimal? WholesalePrice { get; set; }
}
