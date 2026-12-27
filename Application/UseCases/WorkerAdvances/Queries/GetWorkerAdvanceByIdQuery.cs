using Application.DTOs.Response;
using Application.DTOs.WorkerAdvances;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.WorkerAdvances;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.WorkerAdvances.Queries;

public class GetWorkerAdvanceByIdQuery(int id) : IRequest<BaseApiResponse<WorkerAdvanceDto>>
{
    public int Id { get; set; } = id;
}

public class GetWorkerAdvanceByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetWorkerAdvanceByIdQueryHandler> Logger) : IRequestHandler<GetWorkerAdvanceByIdQuery, BaseApiResponse<WorkerAdvanceDto>>
{
    public async Task<BaseApiResponse<WorkerAdvanceDto>> Handle(GetWorkerAdvanceByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(WorkerAdvance), request.Id);
        var model = await UnitOfWork.GetRepository<WorkerAdvance>().GetByIdWithSpec(new GetWorkerAdvanceSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(WorkerAdvance), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<WorkerAdvanceDto>.Success(WorkerAdvanceDto.FromEntit(model, names));
    }
}
