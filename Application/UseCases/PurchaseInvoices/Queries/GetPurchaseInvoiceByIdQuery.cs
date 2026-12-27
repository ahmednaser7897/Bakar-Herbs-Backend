using Application.DTOs.PurchaseInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.PurchaseInvoices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseInvoices.Queries;

public class GetPurchaseInvoiceByIdQuery(int id) : IRequest<BaseApiResponse<PurchaseInvoiceDto>>
{
    public int Id { get; set; } = id;
}

public class GetPurchaseInvoiceByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, IReportService ReportService, ILogger<GetPurchaseInvoiceByIdQueryHandler> Logger) : IRequestHandler<GetPurchaseInvoiceByIdQuery, BaseApiResponse<PurchaseInvoiceDto>>
{
    public async Task<BaseApiResponse<PurchaseInvoiceDto>> Handle(GetPurchaseInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(PurchaseInvoice), request.Id);
        var model = await UnitOfWork.GetRepository<PurchaseInvoice>().GetByIdWithSpec(new GetPurchaseInvoiceSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(PurchaseInvoice), request.Id);
        var names = await AuthService.GetUserNames();
        var totals = await ReportService.GetInvoiceTotals([model.Id]);
        return BaseApiResponse<PurchaseInvoiceDto>.Success(PurchaseInvoiceDto.FromEntit(model, names, totals.GetValueOrDefault(model.Id)));
    }
}
