using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.SupplierPayments.Commands;

public class DeleteSupplierPaymentCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteSupplierPaymentCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteSupplierPaymentCommandHandler> Logger) : IRequestHandler<DeleteSupplierPaymentCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteSupplierPaymentCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(SupplierPayment), request.Id);
        var model = await UnitOfWork.GetRepository<SupplierPayment>().GetById(request.Id) ?? throw new NotFoundException(nameof(SupplierPayment), request.Id);
        await UnitOfWork.GetRepository<SupplierPayment>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
