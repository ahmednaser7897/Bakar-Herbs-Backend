using Application.DTOs.Products;
using Application.DTOs.PurchaseInvoices;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Offers;
using Domain.Specification.Products;
using Domain.Specification.PurchaseInvoices;
using static Application.Resources.LocalizableHelber;

namespace Application.Services;

public class ProductService(IUnitOfWork UnitOfWork) : IProductService
{
    public async Task SaveImages(int productId, List<string> urls)
    {
        var repository = UnitOfWork.GetRepository<ProductImage>();
        foreach (var old in await repository.GetAllWithSpec(new GetProductImagesSpec(productId)))
            await repository.Remove(old.Id);
        for (var i = 0; i < urls.Count; i++)
            await repository.Add(new ProductImage { ProductId = productId, Url = urls[i], SortOrder = i });
        await UnitOfWork.Complete();
    }

    public async Task SavePacks(int productId, List<CreateProductPackDto> packs)
    {
        var repository = UnitOfWork.GetRepository<ProductPack>();
        var oldPacks = await repository.GetAllWithSpec(new GetProductPacksSpec(productId));
        // Ids by position, because a new pack may hold another new pack that has no Id yet
        var ids = new List<int>();
        for (var i = 0; i < packs.Count; i++)
        {
            var dto = packs[i];
            if (dto.SmallerIndex is int index && (index < 0 || index >= i))
                throw new BadRequestException("The smaller pack must come before the bigger one");
            _ = await UnitOfWork.GetRepository<ProductUnit>().GetById(dto.UnitId) ?? throw new NotFoundException(nameof(ProductUnit), dto.UnitId);
            var pack = new ProductPack
            {
                ProductId = productId,
                UnitId = dto.UnitId,
                QtyOfSmaller = dto.QtyOfSmaller,
                SmallerPackId = dto.SmallerIndex is int smaller ? ids[smaller] : null,
            };
            if (dto.Id is int id && oldPacks.Any(x => x.Id == id))
            {
                pack.Id = id;
                await repository.Update(pack);
            }
            else
            {
                await repository.Add(pack);
            }
            await UnitOfWork.Complete();
            ids.Add(pack.Id);
        }
        foreach (var old in oldPacks.Where(x => !ids.Contains(x.Id)))
            await repository.Remove(old.Id);
        await UnitOfWork.Complete();
    }

    public async Task<Dictionary<int, ProductOfferDto>> GetBestOffers(IEnumerable<Product> products)
    {
        var byId = products.DistinctBy(x => x.Id).ToDictionary(x => x.Id);
        var best = new Dictionary<int, ProductOfferDto>();
        if (byId.Count == 0) return best;
        var offers = await UnitOfWork.GetRepository<Offer>().GetAllWithSpec(new GetRunningOffersSpec(ShopClock.Today, [.. byId.Keys]));
        foreach (var offer in offers.Where(x => x.Type != OfferType.Bundle))
        {
            foreach (var item in offer.Items.Where(x => byId.ContainsKey(x.ProductId)))
            {
                var price = PricingCalculator.OfferUnitPrice(offer, byId[item.ProductId].RetailPrice);
                if (best.TryGetValue(item.ProductId, out var current) && current.UnitPrice <= price) continue;
                best[item.ProductId] = new ProductOfferDto { Id = offer.Id, Name = GetLocalized(offer.NameEn, offer.NameAr), UnitPrice = price, EndsAt = offer.EndsAt };
            }
        }
        return best;
    }

    public async Task<List<CostAlertDto>> RefreshCosts(IEnumerable<int> productIds)
    {
        var alerts = new List<CostAlertDto>();
        foreach (var productId in productIds.Distinct())
        {
            var product = await UnitOfWork.GetRepository<Product>().GetById(productId);
            if (product == null) continue;
            var last = (await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetAllWithSpec(new GetLastPurchaseItemSpec(productId))).FirstOrDefault();
            var oldCost = product.LastPurchaseCost;
            if (oldCost == last?.BaseUnitCost) continue;
            product.LastPurchaseCost = last?.BaseUnitCost;
            if (last != null && oldCost != null && last.BaseUnitCost > oldCost)
            {
                product.PriceReviewNeeded = true;
                alerts.Add(new CostAlertDto
                {
                    ProductId = product.Id,
                    ProductName = GetLocalized(product.NameEn, product.NameAr),
                    OldCost = oldCost.Value,
                    NewCost = last.BaseUnitCost,
                    RetailPrice = product.RetailPrice,
                    WholesalePrice = product.WholesalePrice,
                });
            }
            await UnitOfWork.GetRepository<Product>().Update(product);
        }
        await UnitOfWork.Complete();
        return alerts;
    }

    public async Task<LineUnit> GetLineUnit(int productId, int? packId)
    {
        var product = await UnitOfWork.GetRepository<Product>().GetByIdWithSpec(new GetProductSpec(null), productId) ?? throw new NotFoundException(nameof(Product), productId);
        if (packId == null) return new LineUnit(product, product.BaseUnit.NameAr, 1);
        var pack = product.Packs.FirstOrDefault(x => x.Id == packId) ?? throw new NotFoundException(nameof(ProductPack), packId);
        return new LineUnit(product, pack.Unit.NameAr, PricingCalculator.PackBaseQuantity(pack, product.Packs));
    }
}
