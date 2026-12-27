using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

public class GetHomeQuery : IRequest<BaseApiResponse<HomeDto>>;

public class GetHomeQueryHandler(IReportService ReportService, ILogger<GetHomeQueryHandler> Logger) : IRequestHandler<GetHomeQuery, BaseApiResponse<HomeDto>>
{
    public async Task<BaseApiResponse<HomeDto>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetHomeQuery));
        return BaseApiResponse<HomeDto>.Success(await ReportService.GetHome());
    }
}
