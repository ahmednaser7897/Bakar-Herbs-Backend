using Application.DTOs.Response;
using Application.DTOs.WorkerAdvances;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.WorkerAdvances.Commands;

// Returns the new id
public class CreateWorkerAdvanceCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateWorkerAdvanceDto Dto { get; set; }
}

public class CreateWorkerAdvanceCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateWorkerAdvanceCommandHandler> Logger) : IRequestHandler<CreateWorkerAdvanceCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateWorkerAdvanceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(WorkerAdvance));
        await WorkerAdvanceRules.Check(UnitOfWork, request.Dto);
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<WorkerAdvance>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
