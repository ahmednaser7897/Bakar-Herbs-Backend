using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Suppliers.Commands;

public class DeleteSupplierCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteSupplierCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteSupplierCommandHandler> Logger) : IRequestHandler<DeleteSupplierCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Supplier), request.Id);
        var model = await UnitOfWork.GetRepository<Supplier>().GetById(request.Id) ?? throw new NotFoundException(nameof(Supplier), request.Id);
        if (await UnitOfWork.GetRepository<Product>().Any(x => x.SupplierId == model.Id) || await UnitOfWork.GetRepository<PurchaseInvoice>().Any(x => x.SupplierId == model.Id) || await UnitOfWork.GetRepository<SupplierPayment>().Any(x => x.SupplierId == model.Id) || await UnitOfWork.GetRepository<PurchaseReturn>().Any(x => x.SupplierId == model.Id) || await UnitOfWork.GetRepository<Shortage>().Any(x => x.SupplierId == model.Id))
            throw new BadRequestException("It is used in other records, so it can't be deleted");
        await UnitOfWork.GetRepository<Supplier>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
