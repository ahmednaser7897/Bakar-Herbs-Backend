using Application.DTOs.Reports;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Queries;

public class GetSuppliersReportQuery(DateOnly? from, DateOnly? to) : IRequest<BaseApiResponse<List<SupplierReportDto>>>
{
    public ReportPeriod Period { get; } = ReportPeriod.Create(from, to);
}

public class GetSuppliersReportQueryHandler(IReportService ReportService, ILogger<GetSuppliersReportQueryHandler> Logger) : IRequestHandler<GetSuppliersReportQuery, BaseApiResponse<List<SupplierReportDto>>>
{
    public async Task<BaseApiResponse<List<SupplierReportDto>>> Handle(GetSuppliersReportQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Building the report {Report}", nameof(GetSuppliersReportQuery));
        return BaseApiResponse<List<SupplierReportDto>>.Success(await ReportService.GetSuppliers(request.Period.From, request.Period.To));
    }
}
