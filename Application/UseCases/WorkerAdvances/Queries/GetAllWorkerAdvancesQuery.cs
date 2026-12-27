using Application.DTOs.Response;
using Application.DTOs.WorkerAdvances;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.WorkerAdvances;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.WorkerAdvances.Queries;

public class GetAllWorkerAdvancesQuery(ExpenseParams param) : IRequest<BaseApiResponse<List<WorkerAdvanceDto>>>
{
    public ExpenseParams Param { get; set; } = param;
}

public class GetAllWorkerAdvancesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllWorkerAdvancesQueryHandler> Logger) : IRequestHandler<GetAllWorkerAdvancesQuery, BaseApiResponse<List<WorkerAdvanceDto>>>
{
    public async Task<BaseApiResponse<List<WorkerAdvanceDto>>> Handle(GetAllWorkerAdvancesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(WorkerAdvance));
        var spec = new GetWorkerAdvanceSpec(request.Param);
        var models = await UnitOfWork.GetRepository<WorkerAdvance>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<WorkerAdvance>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<WorkerAdvanceDto>>.Success(data: [.. models.Select(x => WorkerAdvanceDto.FromEntit(x, names))], pagination: pagination);
    }
}
