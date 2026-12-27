using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

public class GetPeriodsQuery(DateOnly? from, DateOnly? to, bool byMonth) : IRequest<BaseApiResponse<List<PeriodRowDto>>>
{
    public ReportPeriod Period { get; } = ReportPeriod.Create(from, to);
    public bool ByMonth { get; } = byMonth;
}

public class GetPeriodsQueryHandler(IReportService ReportService, ILogger<GetPeriodsQueryHandler> Logger) : IRequestHandler<GetPeriodsQuery, BaseApiResponse<List<PeriodRowDto>>>
{
    public async Task<BaseApiResponse<List<PeriodRowDto>>> Handle(GetPeriodsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetPeriodsQuery));
        return BaseApiResponse<List<PeriodRowDto>>.Success(await ReportService.GetPeriods(request.Period.From, request.Period.To, request.ByMonth));
    }
}
