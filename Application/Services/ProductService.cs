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
                WholesalePrice = dto.WholesalePrice,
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

    public async Task<Dictionary<int, LastCost?>> GetLastCosts(IEnumerable<int> productIds)
    {
        var costs = new Dictionary<int, LastCost?>();
        foreach (var productId in productIds.Distinct())
        {
            var last = (await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetAllWithSpec(new GetLastPurchaseItemSpec(productId))).FirstOrDefault();
            costs[productId] = last == null ? null : new LastCost(last.PurchaseInvoiceId, last.BaseUnitCost);
        }
        return costs;
    }

    public async Task<List<CostAlertDto>> RefreshCosts(Dictionary<int, LastCost?> before)
    {
        var alerts = new List<CostAlertDto>();
        var after = await GetLastCosts(before.Keys);
        foreach (var (productId, last) in after)
        {
            // Records are compared by their values: the same invoice with the same cost
            if (last == before[productId]) continue;
            var product = await UnitOfWork.GetRepository<Product>().GetById(productId);
            if (product == null) continue;
            var oldCost = product.LastPurchaseCost;
            if (oldCost == last?.Cost) continue;
            product.LastPurchaseCost = last?.Cost;
            if (last != null && oldCost != null && last.Cost > oldCost)
            {
                product.PriceReviewNeeded = true;
                alerts.Add(new CostAlertDto
                {
                    ProductId = product.Id,
                    ProductName = GetLocalized(product.NameEn, product.NameAr),
                    OldCost = oldCost.Value,
                    NewCost = last.Cost,
                    RetailPrice = product.RetailPrice,
                });
            }
            await UnitOfWork.GetRepository<Product>().Update(product);
        }
        await UnitOfWork.Complete();
        return alerts;
    }

    public async Task SavePrices(IEnumerable<CreatePurchaseLineDto> lines, List<CostAlertDto> alerts)
    {
        foreach (var line in lines.Where(x => x.Prices != null))
        {
            var prices = line.Prices!;
            var product = await UnitOfWork.GetRepository<Product>().GetById(line.ProductId) ?? throw new NotFoundException(nameof(Product), line.ProductId);
            foreach (var packPrice in prices.Packs)
            {
                var pack = await UnitOfWork.GetRepository<ProductPack>().GetById(packPrice.Id);
                if (pack == null || pack.ProductId != product.Id) throw new NotFoundException(nameof(ProductPack), packPrice.Id);
                pack.WholesalePrice = packPrice.WholesalePrice;
                await UnitOfWork.GetRepository<ProductPack>().Update(pack);
            }
            await UnitOfWork.Complete();

            product.RetailPrice = prices.RetailPrice ?? product.RetailPrice;
            var packs = await UnitOfWork.GetRepository<ProductPack>().GetAllWithSpec(new GetProductPacksSpec(product.Id));
            if (packs.Any(x => x.WholesalePrice != null))
            {
                product.WholesalePrice = null;
                product.WholesaleMinQty = null;
            }
            else if (prices.WholesalePrice != null)
            {
                if (product.WholesaleMinQty == null) throw new BadRequestException("Write the smallest wholesale quantity");
                product.WholesalePrice = prices.WholesalePrice;
            }
            // New prices were just written, so they only need another look when they lose money
            var tiers = PricingCalculator.WholesaleTiers(new Product { NameAr = product.NameAr, WholesalePrice = product.WholesalePrice, WholesaleMinQty = product.WholesaleMinQty, Packs = [.. packs] });
            product.PriceReviewNeeded = product.RetailPrice < product.LastPurchaseCost || tiers.Any(x => x.Price < product.LastPurchaseCost);
            if (!product.PriceReviewNeeded) alerts.RemoveAll(x => x.ProductId == product.Id);
            foreach (var alert in alerts.Where(x => x.ProductId == product.Id)) alert.RetailPrice = product.RetailPrice;
            await UnitOfWork.GetRepository<Product>().Update(product);
            await UnitOfWork.Complete();
        }
    }

    public async Task<LineUnit> GetLineUnit(int productId, int? packId)
    {
        var product = await UnitOfWork.GetRepository<Product>().GetByIdWithSpec(new GetProductSpec(null), productId) ?? throw new NotFoundException(nameof(Product), productId);
        if (packId == null) return new LineUnit(product, product.BaseUnit.NameAr, 1);
        var pack = product.Packs.FirstOrDefault(x => x.Id == packId) ?? throw new NotFoundException(nameof(ProductPack), packId);
        return new LineUnit(product, pack.Unit.NameAr, PricingCalculator.PackBaseQuantity(pack, product.Packs));
    }
}
