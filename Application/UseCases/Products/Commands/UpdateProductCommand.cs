using Application.DTOs.Products;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Products;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Commands;

public class UpdateProductCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateProductDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateProductCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<UpdateProductCommandHandler> Logger) : IRequestHandler<UpdateProductCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Product), request.Id);
        var model = await UnitOfWork.GetRepository<Product>().GetById(request.Id) ?? throw new NotFoundException(nameof(Product), request.Id);
        request.Dto.Id = model.Id;
        await ProductRules.Check(UnitOfWork, request.Dto);
        var updated = request.Dto.ToEntit();
        updated.Barcode = model.Barcode;
        // Old invoices are counted in the base unit
        if (updated.BaseUnitId != model.BaseUnitId && await ProductRules.IsPurchased(UnitOfWork, model.Id))
            throw new BadRequestException("The base unit can't be changed after the product is used in invoices");
        // Saving new prices or a new cost means they were reviewed
        var oldPacks = await UnitOfWork.GetRepository<ProductPack>().GetAllWithSpec(new GetProductPacksSpec(model.Id));
        updated.PriceReviewNeeded = model.PriceReviewNeeded && updated.RetailPrice == model.RetailPrice
            && updated.WholesalePrice == model.WholesalePrice && updated.LastPurchaseCost == model.LastPurchaseCost
            && request.Dto.Packs.All(x => x.WholesalePrice == oldPacks.FirstOrDefault(old => old.Id == x.Id)?.WholesalePrice);
        await UnitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await UnitOfWork.GetRepository<Product>().Update(updated);
            await UnitOfWork.Complete();
            await ProductService.SaveImages(model.Id, request.Dto.ImageUrls);
            await ProductService.SavePacks(model.Id, request.Dto.Packs);
            await UnitOfWork.CommitTransactionAsync(cancellationToken);
            return BaseApiResponse<bool>.Success(true, "Updated successfully");
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
