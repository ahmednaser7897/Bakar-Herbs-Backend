using Domain.Abstraction;

namespace Domain.Entities;

public class PurchaseReturnItem : IEntity
{
    // PurchaseReturnItem must have a PurchaseReturn
    public int PurchaseReturnId { get; set; }
    public PurchaseReturn PurchaseReturn { get; set; } = null!;
    // PurchaseReturnItem must have a Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    // PurchaseReturnItem may have a ProductPack
    public int? ProductPackId { get; set; }
    public ProductPack? ProductPack { get; set; }
    public required string UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal LineTotal { get; set; }
}
