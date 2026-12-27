using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

// Prices of one base unit (a kilo, a bottle)
public record UnitPrices(decimal Retail, decimal? Wholesale, decimal? WholesaleMinQty, decimal? Offer);

public record PricedLine(decimal Quantity, decimal BaseQuantity, decimal UnitPrice, decimal LineTotal, PriceType PriceType);

// Pure calculations with no database, so they are easy to test
public static class PricingCalculator
{
    // How many base units are in a pack. The big vanilla box = 10 small ones = 10 x 12 bags
    public static decimal PackBaseQuantity(ProductPack pack, IEnumerable<ProductPack> packs)
    {
        var byId = packs.ToDictionary(x => x.Id);
        var quantity = pack.QtyOfSmaller;
        var visited = new HashSet<int> { pack.Id };
        while (pack.SmallerPackId is int smallerId && byId.TryGetValue(smallerId, out var smaller) && visited.Add(smallerId))
        {
            quantity *= smaller.QtyOfSmaller;
            pack = smaller;
        }
        return quantity;
    }

    public static decimal OfferUnitPrice(Offer offer, decimal retail) => offer.Type == OfferType.Percent
        ? Money(retail * (100 - (offer.DiscountPercent ?? 0)) / 100)
        : offer.Price ?? retail;

    // Retail, wholesale (from its minimum quantity) or offer: always the lowest
    public static (decimal Price, PriceType Type) BestPrice(UnitPrices prices, decimal baseQuantity)
    {
        var best = (Price: prices.Retail, Type: PriceType.Retail);
        if (prices.Wholesale is decimal wholesale && baseQuantity >= (prices.WholesaleMinQty ?? 0) && wholesale < best.Price)
            best = (wholesale, PriceType.Wholesale);
        if (prices.Offer is decimal offer && offer < best.Price)
            best = (offer, PriceType.Offer);
        return best;
    }

    // Sold by quantity: half a kilo, 2 cartons
    public static PricedLine ByQuantity(UnitPrices prices, decimal quantity, decimal packBaseQuantity, decimal? manualUnitPrice)
    {
        var baseQuantity = Quantity(quantity * packBaseQuantity);
        if (manualUnitPrice is decimal manual)
            return new PricedLine(quantity, baseQuantity, manual, Money(manual * quantity), PriceType.Manual);
        var (price, type) = BestPrice(prices, baseQuantity);
        var unitPrice = Money(price * packBaseQuantity);
        return new PricedLine(quantity, baseQuantity, unitPrice, Money(unitPrice * quantity), type);
    }

    // Sold by amount: 30 EGP of cocoa. The total stays exactly what was typed, even if the weight is rounded
    public static PricedLine ByAmount(UnitPrices prices, decimal amount, decimal? manualUnitPrice)
    {
        var (price, type) = manualUnitPrice is decimal manual ? (manual, PriceType.Manual) : BestPrice(prices, 0);
        if (type != PriceType.Manual && prices.Wholesale is decimal wholesale && wholesale > 0 && wholesale < price
            && amount / wholesale >= (prices.WholesaleMinQty ?? 0))
            (price, type) = (wholesale, PriceType.Wholesale);
        if (price <= 0) throw new BadRequestException("The price must be greater than zero");
        var quantity = Quantity(amount / price);
        if (quantity <= 0) throw new BadRequestException("The amount is too small");
        return new PricedLine(quantity, quantity, price, Money(amount), type);
    }

    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    public static decimal Quantity(decimal value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);
    public static decimal Cost(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
