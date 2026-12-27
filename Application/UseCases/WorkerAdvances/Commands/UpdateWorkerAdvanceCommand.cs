using Application.DTOs.Response;
using Application.DTOs.WorkerAdvances;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.WorkerAdvances.Commands;

public class UpdateWorkerAdvanceCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateWorkerAdvanceDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateWorkerAdvanceCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateWorkerAdvanceCommandHandler> Logger) : IRequestHandler<UpdateWorkerAdvanceCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateWorkerAdvanceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(WorkerAdvance), request.Id);
        var model = await UnitOfWork.GetRepository<WorkerAdvance>().GetById(request.Id) ?? throw new NotFoundException(nameof(WorkerAdvance), request.Id);
        request.Dto.Id = model.Id;
        await WorkerAdvanceRules.Check(UnitOfWork, request.Dto);
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<WorkerAdvance>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
