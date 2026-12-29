using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

// Prices of one base unit (a kilo, a bottle)
public record UnitPrices(decimal Retail, IReadOnlyList<WholesaleTier> Wholesale, decimal? Offer);

// From this quantity, one base unit costs this price
public record WholesaleTier(decimal MinQty, decimal Price);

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

    // The wholesale prices from the smallest quantity. A box of 12 for 340 = from 12 pieces, 340 / 12 for each.
    // The price isn't rounded here, so a whole box is still exactly 340
    public static List<WholesaleTier> WholesaleTiers(Product product)
    {
        var packs = product.Packs.Where(x => x.WholesalePrice != null).ToList();
        if (packs.Count > 0)
        {
            return [.. packs.Select(x => (Quantity: PackBaseQuantity(x, product.Packs), Price: x.WholesalePrice!.Value))
                .Select(x => new WholesaleTier(x.Quantity, x.Price / x.Quantity)).OrderBy(x => x.MinQty)];
        }
        return product.WholesalePrice is decimal price ? [new WholesaleTier(product.WholesaleMinQty ?? 0, price)] : [];
    }

    // The price of the biggest tier this quantity reaches
    public static decimal? WholesaleUnitPrice(IEnumerable<WholesaleTier> tiers, decimal baseQuantity) =>
        tiers.LastOrDefault(x => baseQuantity >= x.MinQty)?.Price;

    public static decimal OfferUnitPrice(Offer offer, decimal retail) => offer.Type == OfferType.Percent
        ? Money(retail * (100 - (offer.DiscountPercent ?? 0)) / 100)
        : offer.Price ?? retail;

    // Retail, wholesale (from its minimum quantity) or offer: always the lowest
    public static (decimal Price, PriceType Type) BestPrice(UnitPrices prices, decimal baseQuantity)
    {
        var best = (Price: prices.Retail, Type: PriceType.Retail);
        if (WholesaleUnitPrice(prices.Wholesale, baseQuantity) is decimal wholesale && wholesale < best.Price)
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
        return new PricedLine(quantity, baseQuantity, unitPrice, Money(price * packBaseQuantity * quantity), type);
    }

    // Sold by amount: 30 EGP of cocoa. The total stays exactly what was typed, even if the weight is rounded
    public static PricedLine ByAmount(UnitPrices prices, decimal amount, decimal? manualUnitPrice)
    {
        var (price, type) = manualUnitPrice is decimal manual ? (manual, PriceType.Manual) : BestPrice(prices, 0);
        var tier = type == PriceType.Manual ? null : prices.Wholesale.LastOrDefault(x => x.Price > 0 && amount / x.Price >= x.MinQty);
        if (tier != null && tier.Price < price) (price, type) = (tier.Price, PriceType.Wholesale);
        if (price <= 0) throw new BadRequestException("The price must be greater than zero");
        var quantity = Quantity(amount / price);
        if (quantity <= 0) throw new BadRequestException("The amount is too small");
        return new PricedLine(quantity, quantity, Money(price), Money(amount), type);
    }

    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    public static decimal Quantity(decimal value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);
    public static decimal Cost(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
