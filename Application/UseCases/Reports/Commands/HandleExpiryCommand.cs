using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Reports.Commands;

// Hides an expiry alert after the product was sold or removed, because the app doesn't count the stock
public class HandleExpiryCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class HandleExpiryCommandHandler(IUnitOfWork UnitOfWork, ILogger<HandleExpiryCommandHandler> Logger) : IRequestHandler<HandleExpiryCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(HandleExpiryCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Hiding the expiry alert of line {Id}", request.Id);
        var model = await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetById(request.Id) ?? throw new NotFoundException(nameof(PurchaseInvoiceItem), request.Id);
        model.ExpiryHandled = true;
        await UnitOfWork.GetRepository<PurchaseInvoiceItem>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
