using Application.DTOs.PurchaseReturns;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;
using Domain.Specification.PurchaseReturns;

namespace Application.UseCases.PurchaseReturns.Commands;

public class UpdatePurchaseReturnCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreatePurchaseReturnDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdatePurchaseReturnCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<UpdatePurchaseReturnCommandHandler> Logger) : IRequestHandler<UpdatePurchaseReturnCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdatePurchaseReturnCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(PurchaseReturn), request.Id);
        _ = await UnitOfWork.GetRepository<PurchaseReturn>().GetById(request.Id) ?? throw new NotFoundException(nameof(PurchaseReturn), request.Id);
        request.Dto.Id = request.Id;
        var model = await PurchaseReturnRules.Build(UnitOfWork, ProductService, request.Dto);
        var repository = UnitOfWork.GetRepository<PurchaseReturnItem>();
        foreach (var item in await repository.GetAllWithSpec(new GetPurchaseReturnItemsSpec(request.Id))) await repository.Remove(item.Id);
        // The new lines have no Id, so EF adds them with the parent
        await UnitOfWork.GetRepository<PurchaseReturn>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
