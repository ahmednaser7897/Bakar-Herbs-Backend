using Application.DTOs.Response;
using Application.DTOs.SupplierPayments;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.SupplierPayments;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.SupplierPayments.Queries;

public class GetAllSupplierPaymentsQuery(PurchaseParams param) : IRequest<BaseApiResponse<List<SupplierPaymentDto>>>
{
    public PurchaseParams Param { get; set; } = param;
}

public class GetAllSupplierPaymentsQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllSupplierPaymentsQueryHandler> Logger) : IRequestHandler<GetAllSupplierPaymentsQuery, BaseApiResponse<List<SupplierPaymentDto>>>
{
    public async Task<BaseApiResponse<List<SupplierPaymentDto>>> Handle(GetAllSupplierPaymentsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(SupplierPayment));
        var spec = new GetSupplierPaymentSpec(request.Param);
        var models = await UnitOfWork.GetRepository<SupplierPayment>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<SupplierPayment>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<SupplierPaymentDto>>.Success(data: [.. models.Select(x => SupplierPaymentDto.FromEntit(x, names))], pagination: pagination);
    }
}
