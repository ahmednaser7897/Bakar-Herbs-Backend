using Application.DTOs.Products;
using Application.DTOs.PurchaseInvoices;
using Domain.Entities;

namespace Application.InterfacesServices;

public interface IProductService
{
    // Saves the images and packs of a product that already has an Id
    Task SaveImages(int productId, List<string> urls);
    Task SavePacks(int productId, List<CreateProductPackDto> packs);
    // The lowest offer running today for each product. Bundles are not a price for one product
    Task<Dictionary<int, ProductOfferDto>> GetBestOffers(IEnumerable<Product> products);
    // Sets the last cost from the invoices and returns the products that became more expensive
    Task<List<CostAlertDto>> RefreshCosts(IEnumerable<int> productIds);
    // The unit a line is written in: the base unit, or one of the product's packs
    Task<LineUnit> GetLineUnit(int productId, int? packId);
}

public record LineUnit(Product Product, string Name, decimal BaseQuantity);
