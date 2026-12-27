using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.WorkerAdvances.Commands;

public class DeleteWorkerAdvanceCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteWorkerAdvanceCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteWorkerAdvanceCommandHandler> Logger) : IRequestHandler<DeleteWorkerAdvanceCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteWorkerAdvanceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(WorkerAdvance), request.Id);
        var model = await UnitOfWork.GetRepository<WorkerAdvance>().GetById(request.Id) ?? throw new NotFoundException(nameof(WorkerAdvance), request.Id);
        await WorkerAdvanceRules.CheckBalance(UnitOfWork, model.WorkerId, exceptAdvanceId: model.Id);
        await UnitOfWork.GetRepository<WorkerAdvance>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
