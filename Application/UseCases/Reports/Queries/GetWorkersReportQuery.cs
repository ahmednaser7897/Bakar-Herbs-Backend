using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

public class GetWorkersReportQuery(DateOnly? from, DateOnly? to) : IRequest<BaseApiResponse<List<WorkerReportDto>>>
{
    public ReportPeriod Period { get; } = ReportPeriod.Create(from, to);
}

public class GetWorkersReportQueryHandler(IReportService ReportService, ILogger<GetWorkersReportQueryHandler> Logger) : IRequestHandler<GetWorkersReportQuery, BaseApiResponse<List<WorkerReportDto>>>
{
    public async Task<BaseApiResponse<List<WorkerReportDto>>> Handle(GetWorkersReportQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetWorkersReportQuery));
        return BaseApiResponse<List<WorkerReportDto>>.Success(await ReportService.GetWorkers(request.Period.From, request.Period.To));
    }
}
