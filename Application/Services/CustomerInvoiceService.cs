using Application.DTOs.CustomerInvoices;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Offers;

namespace Application.Services;

public class CustomerInvoiceService(IUnitOfWork UnitOfWork, IProductService ProductService) : ICustomerInvoiceService
{
    public async Task<PricedInvoice> Price(CreateCustomerInvoiceDto dto)
    {
        if (dto.Items.Count == 0) throw new BadRequestException("Add one product at least");
        var items = new List<CustomerInvoiceItem>();
        var costs = new List<decimal?>();
        foreach (var line in dto.Items)
        {
            var (item, cost) = line.OfferId is int offerId ? await PriceBundle(offerId, line) : await PriceProduct(line);
            items.Add(item);
            costs.Add(cost);
        }
        var subtotal = items.Sum(x => x.LineTotal);
        if (dto.DiscountAmount > subtotal) throw new BadRequestException("The discount is more than the total");
        var invoice = new CustomerInvoice
        {
            InvoiceDate = dto.InvoiceDate ?? ShopClock.Today,
            CustomerName = string.IsNullOrWhiteSpace(dto.CustomerName) ? null : dto.CustomerName.Trim(),
            Subtotal = subtotal,
            DiscountAmount = dto.DiscountAmount,
            Total = subtotal - dto.DiscountAmount,
            Items = items,
        };
        return new PricedInvoice(invoice, costs);
    }

    private async Task<(CustomerInvoiceItem, decimal?)> PriceProduct(CreateCustomerLineDto line)
    {
        if (line.ProductId is not int productId) throw new BadRequestException("Choose the product");
        var unit = await ProductService.GetLineUnit(productId, line.ProductPackId);
        var product = unit.Product;
        if (!product.IsActive) throw new BadRequestException("This product is stopped");
        var offer = (await ProductService.GetBestOffers([product])).GetValueOrDefault(product.Id);
        var prices = new UnitPrices(product.RetailPrice, product.WholesalePrice, product.WholesaleMinQty, offer?.UnitPrice);

        PricedLine priced;
        if (line.Amount is decimal amount)
        {
            if (line.ProductPackId != null || product.BaseUnit.Type != UnitType.Weight)
                throw new BadRequestException("Only products sold by weight can be sold by amount");
            priced = PricingCalculator.ByAmount(prices, amount, line.ManualUnitPrice);
        }
        else
        {
            if (line.Quantity is not decimal quantity) throw new BadRequestException("The quantity must be greater than zero");
            priced = PricingCalculator.ByQuantity(prices, quantity, unit.BaseQuantity, line.ManualUnitPrice);
        }
        var item = new CustomerInvoiceItem
        {
            ProductId = product.Id,
            OfferId = priced.PriceType == PriceType.Offer ? offer?.Id : null,
            ItemName = product.NameAr,
            UnitName = unit.Name,
            Quantity = priced.Quantity,
            BaseQuantity = priced.BaseQuantity,
            UnitPrice = priced.UnitPrice,
            PriceType = priced.PriceType,
            LineTotal = priced.LineTotal,
        };
        return (item, product.LastPurchaseCost * priced.BaseQuantity);
    }

    // A bundle is one line with the name of the offer
    private async Task<(CustomerInvoiceItem, decimal?)> PriceBundle(int offerId, CreateCustomerLineDto line)
    {
        var offer = await UnitOfWork.GetRepository<Offer>().GetByIdWithSpec(new GetOfferSpec(null), offerId) ?? throw new NotFoundException(nameof(Offer), offerId);
        var today = ShopClock.Today;
        if (offer.Type != OfferType.Bundle || !offer.IsActive || offer.StartsAt > today || offer.EndsAt < today)
            throw new BadRequestException("This offer isn't running");
        var quantity = line.Quantity ?? 1;
        if (quantity != Math.Floor(quantity)) throw new BadRequestException("A bundle is sold in whole numbers");
        var price = line.ManualUnitPrice ?? offer.Price ?? 0;
        var item = new CustomerInvoiceItem
        {
            OfferId = offer.Id,
            ItemName = offer.NameAr,
            UnitName = "عرض",
            Quantity = quantity,
            BaseQuantity = quantity,
            UnitPrice = price,
            PriceType = line.ManualUnitPrice != null ? PriceType.Manual : PriceType.Offer,
            LineTotal = PricingCalculator.Money(price * quantity),
        };
        decimal? cost = offer.Items.Any(x => x.Product.LastPurchaseCost == null) ? null
            : offer.Items.Sum(x => x.Product.LastPurchaseCost!.Value * x.BaseQuantity) * quantity;
        return (item, cost);
    }
}
