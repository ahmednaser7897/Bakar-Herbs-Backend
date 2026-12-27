using Application.DTOs.Products;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.Products;

public static class ProductRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateProductDto dto)
    {
        _ = await unitOfWork.GetRepository<Category>().GetById(dto.CategoryId) ?? throw new BadRequestException("Choose the category");
        _ = await unitOfWork.GetRepository<ProductUnit>().GetById(dto.BaseUnitId) ?? throw new BadRequestException("Choose the base unit");
        if (dto.BrandId is int brandId) _ = await unitOfWork.GetRepository<Brand>().GetById(brandId) ?? throw new NotFoundException(nameof(Brand), brandId);
        if (dto.SupplierId is int supplierId) _ = await unitOfWork.GetRepository<Supplier>().GetById(supplierId) ?? throw new NotFoundException(nameof(Supplier), supplierId);
        if (dto.WholesalePrice != null && dto.WholesaleMinQty == null) throw new BadRequestException("Write the smallest wholesale quantity");
        var barcode = dto.Barcode?.Trim();
        if (!string.IsNullOrEmpty(barcode) && await unitOfWork.GetRepository<Product>().Any(x => x.Barcode == barcode && x.Id != dto.Id))
            throw new ConflictException("The barcode is used for another product");
    }

    public static async Task<bool> IsPurchased(IUnitOfWork unitOfWork, int productId) =>
        await unitOfWork.GetRepository<PurchaseInvoiceItem>().Any(x => x.ProductId == productId);
}
