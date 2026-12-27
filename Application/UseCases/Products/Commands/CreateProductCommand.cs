using Application.DTOs.Products;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Commands;

// Returns the new id
public class CreateProductCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateProductDto Dto { get; set; }
}

public class CreateProductCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<CreateProductCommandHandler> Logger) : IRequestHandler<CreateProductCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity} with Name {Name}", nameof(Product), request.Dto.NameAr);
        await ProductRules.Check(UnitOfWork, request.Dto);
        await UnitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var model = request.Dto.ToEntit();
            await UnitOfWork.GetRepository<Product>().Add(model);
            await UnitOfWork.Complete();
            await ProductService.SaveImages(model.Id, request.Dto.ImageUrls);
            await ProductService.SavePacks(model.Id, request.Dto.Packs);
            await UnitOfWork.CommitTransactionAsync(cancellationToken);
            return BaseApiResponse<int>.Success(model.Id, "Saved successfully");
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
