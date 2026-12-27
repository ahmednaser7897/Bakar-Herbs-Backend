using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

// Products that expire soon, by the number of days in the shop settings
public class GetExpiringQuery : IRequest<BaseApiResponse<List<ExpiringItemDto>>>;

public class GetExpiringQueryHandler(IReportService ReportService, ILogger<GetExpiringQueryHandler> Logger) : IRequestHandler<GetExpiringQuery, BaseApiResponse<List<ExpiringItemDto>>>
{
    public async Task<BaseApiResponse<List<ExpiringItemDto>>> Handle(GetExpiringQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetExpiringQuery));
        return BaseApiResponse<List<ExpiringItemDto>>.Success(await ReportService.GetExpiring());
    }
}
