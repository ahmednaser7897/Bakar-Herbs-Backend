using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.DTOs.Workers;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.Workers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Workers.Queries;

public class GetAllWorkersQuery(ActiveParams param) : IRequest<BaseApiResponse<List<WorkerDto>>>
{
    public ActiveParams Param { get; set; } = param;
}

public class GetAllWorkersQueryHandler(IUnitOfWork UnitOfWork, IReportService ReportService, ILogger<GetAllWorkersQueryHandler> Logger) : IRequestHandler<GetAllWorkersQuery, BaseApiResponse<List<WorkerDto>>>
{
    public async Task<BaseApiResponse<List<WorkerDto>>> Handle(GetAllWorkersQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Worker));
        var spec = new GetWorkerSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Worker>().GetAllWithSpec(spec);
        var totals = await ReportService.GetWorkerTotals([.. models.Select(x => x.Id)]);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Worker>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<WorkerDto>>.Success(data: [.. models.Select(x => WorkerDto.FromEntit(x, totals.GetValueOrDefault(x.Id)))], pagination: pagination);
    }
}
