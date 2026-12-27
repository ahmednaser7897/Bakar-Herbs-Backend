using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Workers.Commands;

public class DeleteWorkerCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteWorkerCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteWorkerCommandHandler> Logger) : IRequestHandler<DeleteWorkerCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteWorkerCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Worker), request.Id);
        var model = await UnitOfWork.GetRepository<Worker>().GetById(request.Id) ?? throw new NotFoundException(nameof(Worker), request.Id);
        if (await UnitOfWork.GetRepository<Expense>().Any(x => x.WorkerId == model.Id) || await UnitOfWork.GetRepository<WorkerAdvance>().Any(x => x.WorkerId == model.Id))
            throw new BadRequestException("It is used in other records. Stop it instead of deleting it");
        await UnitOfWork.GetRepository<Worker>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
