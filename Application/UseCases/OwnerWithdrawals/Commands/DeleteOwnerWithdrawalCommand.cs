using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.OwnerWithdrawals.Commands;

public class DeleteOwnerWithdrawalCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteOwnerWithdrawalCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteOwnerWithdrawalCommandHandler> Logger) : IRequestHandler<DeleteOwnerWithdrawalCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteOwnerWithdrawalCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(OwnerWithdrawal), request.Id);
        var model = await UnitOfWork.GetRepository<OwnerWithdrawal>().GetById(request.Id) ?? throw new NotFoundException(nameof(OwnerWithdrawal), request.Id);
        await UnitOfWork.GetRepository<OwnerWithdrawal>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
