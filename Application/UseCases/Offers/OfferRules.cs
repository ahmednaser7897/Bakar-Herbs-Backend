using Application.DTOs.Offers;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.Offers;

public static class OfferRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateOfferDto dto)
    {
        if (dto.EndsAt < dto.StartsAt) throw new BadRequestException("The end date is before the start date");
        if (dto.Type == OfferType.Percent && dto.DiscountPercent == null) throw new BadRequestException("Write the discount percent");
        if (dto.Type != OfferType.Percent && dto.Price == null) throw new BadRequestException("Write the offer price");
        if (dto.Type == OfferType.Bundle && dto.Items.Count < 2) throw new BadRequestException("A bundle needs two products at least");
        if (dto.Type != OfferType.Bundle && dto.Items.Count != 1) throw new BadRequestException("Choose the product");
        if (dto.Items.DistinctBy(x => x.ProductId).Count() != dto.Items.Count) throw new BadRequestException("A product is written twice");
        foreach (var item in dto.Items)
            _ = await unitOfWork.GetRepository<Product>().GetById(item.ProductId) ?? throw new NotFoundException(nameof(Product), item.ProductId);
    }
}
