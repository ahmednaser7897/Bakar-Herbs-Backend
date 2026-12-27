using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.CustomerInvoices.Commands;

public class DeleteCustomerInvoiceCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteCustomerInvoiceCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteCustomerInvoiceCommandHandler> Logger) : IRequestHandler<DeleteCustomerInvoiceCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteCustomerInvoiceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(CustomerInvoice), request.Id);
        var model = await UnitOfWork.GetRepository<CustomerInvoice>().GetById(request.Id) ?? throw new NotFoundException(nameof(CustomerInvoice), request.Id);
        await UnitOfWork.GetRepository<CustomerInvoice>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
