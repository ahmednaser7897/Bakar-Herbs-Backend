using Application.DTOs.Shortages;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.Shortages;

public static class ShortageRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateShortageDto dto)
    {
        if (dto.Type == ShortageType.LowStock && dto.ProductId == null) throw new BadRequestException("Choose the product");
        if (dto.ProductId == null && string.IsNullOrWhiteSpace(dto.ItemName)) throw new BadRequestException("The name is required");
        if (dto.ProductId is int productId)
        {
            _ = await unitOfWork.GetRepository<Product>().GetById(productId) ?? throw new NotFoundException(nameof(Product), productId);
            if (await unitOfWork.GetRepository<Shortage>().Any(x => x.ProductId == productId && x.ResolvedAt == null && x.Id != dto.Id))
                throw new ConflictException("This product is already in the shortages");
        }
        if (dto.UnitId is int unitId) _ = await unitOfWork.GetRepository<ProductUnit>().GetById(unitId) ?? throw new NotFoundException(nameof(ProductUnit), unitId);
        if (dto.SupplierId is int supplierId) _ = await unitOfWork.GetRepository<Supplier>().GetById(supplierId) ?? throw new NotFoundException(nameof(Supplier), supplierId);
    }
}
