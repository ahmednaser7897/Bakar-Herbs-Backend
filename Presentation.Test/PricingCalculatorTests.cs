using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;

namespace Presentation.Test;

// The numbers come from the examples in the spec
public class PricingCalculatorTests
{
    private static readonly UnitPrices Sugar = new(Retail: 30, Wholesale: 28, WholesaleMinQty: 10, Offer: null);
    private static readonly UnitPrices Cocoa = new(Retail: 300, Wholesale: null, WholesaleMinQty: null, Offer: null);

    [Fact]
    public void ByQuantity_BelowWholesaleMinimum_ShouldUseRetail()
    {
        //act
        var line = PricingCalculator.ByQuantity(Sugar, quantity: 0.5m, packBaseQuantity: 1, manualUnitPrice: null);
        //assert
        line.LineTotal.Should().Be(15);
        line.PriceType.Should().Be(PriceType.Retail);
    }

    [Fact]
    public void ByQuantity_WithOnePackOfTenKilos_ShouldUseWholesale()
    {
        var line = PricingCalculator.ByQuantity(Sugar, quantity: 1, packBaseQuantity: 10, manualUnitPrice: null);

        line.UnitPrice.Should().Be(280);
        line.BaseQuantity.Should().Be(10);
        line.PriceType.Should().Be(PriceType.Wholesale);
    }

    [Theory]
    [InlineData(27, PriceType.Offer, 270)]
    [InlineData(29, PriceType.Wholesale, 280)]
    public void ByQuantity_WithWholesaleAndOffer_ShouldUseTheLowest(int offer, PriceType expectedType, int expectedTotal)
    {
        var line = PricingCalculator.ByQuantity(Sugar with { Offer = offer }, quantity: 10, packBaseQuantity: 1, manualUnitPrice: null);

        line.PriceType.Should().Be(expectedType);
        line.LineTotal.Should().Be(expectedTotal);
    }

    [Fact]
    public void ByAmount_With30PoundsOfCocoa_ShouldGive100Grams()
    {
        var line = PricingCalculator.ByAmount(Cocoa, amount: 30, manualUnitPrice: null);

        line.Quantity.Should().Be(0.1m);
        line.LineTotal.Should().Be(30);
    }

    [Fact]
    public void ByAmount_WhenTheWeightIsRounded_ShouldKeepTheAmount()
    {
        var line = PricingCalculator.ByAmount(Cocoa with { Retail = 290 }, amount: 30, manualUnitPrice: null);

        line.Quantity.Should().Be(0.103m);
        line.LineTotal.Should().Be(30);
    }

    [Fact]
    public void ByAmount_WhenTheAmountReachesWholesale_ShouldUseWholesale()
    {
        var line = PricingCalculator.ByAmount(Sugar, amount: 280, manualUnitPrice: null);

        line.Quantity.Should().Be(10);
        line.PriceType.Should().Be(PriceType.Wholesale);
    }

    [Fact]
    public void ByAmount_WithTinyAmount_ShouldThrow()
    {
        var act = () => PricingCalculator.ByAmount(Cocoa, amount: 0.01m, manualUnitPrice: null);

        act.Should().Throw<BadRequestException>();
    }

    [Fact]
    public void PackBaseQuantity_WithPackInsidePack_ShouldMultiply()
    {
        //arrange: vanilla, small = 12 bags and big = 10 small
        var small = new ProductPack { Id = 1, QtyOfSmaller = 12 };
        var big = new ProductPack { Id = 2, QtyOfSmaller = 10, SmallerPackId = 1 };

        PricingCalculator.PackBaseQuantity(big, [small, big]).Should().Be(120);
    }

    [Fact]
    public void Cost_OfCartonPrice100With12Pieces_ShouldKeepFourDigits()
    {
        PricingCalculator.Cost(100m / 12).Should().Be(8.3333m);
    }
}
