using Domain.Specification.PurchaseReturns;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseReturns.Commands;

public class DeletePurchaseReturnCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeletePurchaseReturnCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeletePurchaseReturnCommandHandler> Logger) : IRequestHandler<DeletePurchaseReturnCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeletePurchaseReturnCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(PurchaseReturn), request.Id);
        var model = await UnitOfWork.GetRepository<PurchaseReturn>().GetById(request.Id) ?? throw new NotFoundException(nameof(PurchaseReturn), request.Id);
        foreach (var item in await UnitOfWork.GetRepository<PurchaseReturnItem>().GetAllWithSpec(new GetPurchaseReturnItemsSpec(model.Id)))
            await UnitOfWork.GetRepository<PurchaseReturnItem>().Remove(item.Id);
        await UnitOfWork.GetRepository<PurchaseReturn>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
