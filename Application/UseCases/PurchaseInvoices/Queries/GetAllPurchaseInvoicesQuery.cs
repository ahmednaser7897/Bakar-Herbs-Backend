using Application.DTOs.PurchaseInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.PurchaseInvoices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseInvoices.Queries;

public class GetAllPurchaseInvoicesQuery(PurchaseParams param) : IRequest<BaseApiResponse<List<PurchaseInvoiceDto>>>
{
    public PurchaseParams Param { get; set; } = param;
}

public class GetAllPurchaseInvoicesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, IReportService ReportService, ILogger<GetAllPurchaseInvoicesQueryHandler> Logger) : IRequestHandler<GetAllPurchaseInvoicesQuery, BaseApiResponse<List<PurchaseInvoiceDto>>>
{
    public async Task<BaseApiResponse<List<PurchaseInvoiceDto>>> Handle(GetAllPurchaseInvoicesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(PurchaseInvoice));
        var spec = new GetPurchaseInvoiceSpec(request.Param);
        var models = await UnitOfWork.GetRepository<PurchaseInvoice>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        var totals = await ReportService.GetInvoiceTotals([.. models.Select(x => x.Id)]);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<PurchaseInvoice>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<PurchaseInvoiceDto>>.Success(data: [.. models.Select(x => PurchaseInvoiceDto.FromEntit(x, names, totals.GetValueOrDefault(x.Id)))], pagination: pagination);
    }
}
