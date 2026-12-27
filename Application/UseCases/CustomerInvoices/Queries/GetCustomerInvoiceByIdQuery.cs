using Application.DTOs.CustomerInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.CustomerInvoices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.CustomerInvoices.Queries;

public class GetCustomerInvoiceByIdQuery(int id) : IRequest<BaseApiResponse<CustomerInvoiceDto>>
{
    public int Id { get; set; } = id;
}

public class GetCustomerInvoiceByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetCustomerInvoiceByIdQueryHandler> Logger) : IRequestHandler<GetCustomerInvoiceByIdQuery, BaseApiResponse<CustomerInvoiceDto>>
{
    public async Task<BaseApiResponse<CustomerInvoiceDto>> Handle(GetCustomerInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(CustomerInvoice), request.Id);
        var model = await UnitOfWork.GetRepository<CustomerInvoice>().GetByIdWithSpec(new GetCustomerInvoiceSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(CustomerInvoice), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<CustomerInvoiceDto>.Success(CustomerInvoiceDto.FromEntit(model, names));
    }
}
