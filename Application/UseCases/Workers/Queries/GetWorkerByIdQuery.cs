using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.DTOs.Workers;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Workers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Workers.Queries;

public class GetWorkerByIdQuery(int id) : IRequest<BaseApiResponse<WorkerDto>>
{
    public int Id { get; set; } = id;
}

public class GetWorkerByIdQueryHandler(IUnitOfWork UnitOfWork, IReportService ReportService, ILogger<GetWorkerByIdQueryHandler> Logger) : IRequestHandler<GetWorkerByIdQuery, BaseApiResponse<WorkerDto>>
{
    public async Task<BaseApiResponse<WorkerDto>> Handle(GetWorkerByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Worker), request.Id);
        var model = await UnitOfWork.GetRepository<Worker>().GetByIdWithSpec(new GetWorkerSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Worker), request.Id);
        var totals = await ReportService.GetWorkerTotals([model.Id]);
        return BaseApiResponse<WorkerDto>.Success(WorkerDto.FromEntit(model, totals.GetValueOrDefault(model.Id)));
    }
}
