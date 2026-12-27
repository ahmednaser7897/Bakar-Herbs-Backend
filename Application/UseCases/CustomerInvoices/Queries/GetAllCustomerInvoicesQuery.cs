using Application.DTOs.CustomerInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.CustomerInvoices;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.CustomerInvoices.Queries;

public class GetAllCustomerInvoicesQuery(DateRangeParams param) : IRequest<BaseApiResponse<List<CustomerInvoiceDto>>>
{
    public DateRangeParams Param { get; set; } = param;
}

public class GetAllCustomerInvoicesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllCustomerInvoicesQueryHandler> Logger) : IRequestHandler<GetAllCustomerInvoicesQuery, BaseApiResponse<List<CustomerInvoiceDto>>>
{
    public async Task<BaseApiResponse<List<CustomerInvoiceDto>>> Handle(GetAllCustomerInvoicesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(CustomerInvoice));
        var spec = new GetCustomerInvoiceSpec(request.Param);
        var models = await UnitOfWork.GetRepository<CustomerInvoice>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<CustomerInvoice>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<CustomerInvoiceDto>>.Success(data: [.. models.Select(x => CustomerInvoiceDto.FromEntit(x, names))], pagination: pagination);
    }
}
