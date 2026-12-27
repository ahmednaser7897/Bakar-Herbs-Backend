using Application.DTOs.PurchaseReturns;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseReturns.Commands;

// Returns the new id
public class CreatePurchaseReturnCommand : IRequest<BaseApiResponse<int>>
{
    public required CreatePurchaseReturnDto Dto { get; set; }
}

public class CreatePurchaseReturnCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<CreatePurchaseReturnCommandHandler> Logger) : IRequestHandler<CreatePurchaseReturnCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreatePurchaseReturnCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(PurchaseReturn));
        var model = await PurchaseReturnRules.Build(UnitOfWork, ProductService, request.Dto);
        await UnitOfWork.GetRepository<PurchaseReturn>().Add(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<int>.Success(model.Id, "Saved successfully");
    }
}
