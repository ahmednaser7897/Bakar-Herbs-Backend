using Application.DTOs.CustomerInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.CustomerInvoices.Commands;

// Returns the new id
public class CreateCustomerInvoiceCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateCustomerInvoiceDto Dto { get; set; }
}

public class CreateCustomerInvoiceCommandHandler(IUnitOfWork UnitOfWork, ICustomerInvoiceService Service, ILogger<CreateCustomerInvoiceCommandHandler> Logger) : IRequestHandler<CreateCustomerInvoiceCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateCustomerInvoiceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity} with {Count} items", nameof(CustomerInvoice), request.Dto.Items.Count);
        var model = (await Service.Price(request.Dto)).Invoice;
        await UnitOfWork.GetRepository<CustomerInvoice>().Add(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<int>.Success(model.Id, "Saved successfully");
    }
}
