using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.DTOs.Suppliers;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.Suppliers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Suppliers.Queries;

public class GetAllSuppliersQuery(PaginationParams param) : IRequest<BaseApiResponse<List<SupplierDto>>>
{
    public PaginationParams Param { get; set; } = param;
}

public class GetAllSuppliersQueryHandler(IUnitOfWork UnitOfWork, IReportService ReportService, ILogger<GetAllSuppliersQueryHandler> Logger) : IRequestHandler<GetAllSuppliersQuery, BaseApiResponse<List<SupplierDto>>>
{
    public async Task<BaseApiResponse<List<SupplierDto>>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Supplier));
        var spec = new GetSupplierSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Supplier>().GetAllWithSpec(spec);
        var totals = await ReportService.GetSupplierTotals([.. models.Select(x => x.Id)]);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Supplier>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<SupplierDto>>.Success(data: [.. models.Select(x => SupplierDto.FromEntit(x, totals.GetValueOrDefault(x.Id)))], pagination: pagination);
    }
}
