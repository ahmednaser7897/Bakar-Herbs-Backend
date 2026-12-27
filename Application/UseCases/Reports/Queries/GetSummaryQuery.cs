using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

public class GetSummaryQuery(DateOnly? from, DateOnly? to) : IRequest<BaseApiResponse<SummaryDto>>
{
    public ReportPeriod Period { get; } = ReportPeriod.Create(from, to);
}

public class GetSummaryQueryHandler(IReportService ReportService, ILogger<GetSummaryQueryHandler> Logger) : IRequestHandler<GetSummaryQuery, BaseApiResponse<SummaryDto>>
{
    public async Task<BaseApiResponse<SummaryDto>> Handle(GetSummaryQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetSummaryQuery));
        return BaseApiResponse<SummaryDto>.Success(await ReportService.GetSummary(request.Period.From, request.Period.To));
    }
}
