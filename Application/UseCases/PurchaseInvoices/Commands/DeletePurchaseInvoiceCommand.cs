using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;
using Domain.Specification.Params;
using Domain.Specification.PurchaseInvoices;
using Domain.Specification.Shortages;
using Domain.Specification.SupplierPayments;

namespace Application.UseCases.PurchaseInvoices.Commands;

// Deletes the invoice with its lines, images and payments
public class DeletePurchaseInvoiceCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeletePurchaseInvoiceCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<DeletePurchaseInvoiceCommandHandler> Logger) : IRequestHandler<DeletePurchaseInvoiceCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeletePurchaseInvoiceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(PurchaseInvoice), request.Id);
        var model = await UnitOfWork.GetRepository<PurchaseInvoice>().GetById(request.Id) ?? throw new NotFoundException(nameof(PurchaseInvoice), request.Id);
        if (await UnitOfWork.GetRepository<PurchaseReturn>().Any(x => x.PurchaseInvoiceId == model.Id))
            throw new BadRequestException("Delete the returns of this order first");
        await UnitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var items = await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetAllWithSpec(new GetPurchaseInvoiceItemsSpec(model.Id));
            var lastCosts = await ProductService.GetLastCosts(items.Select(x => x.ProductId));
            foreach (var item in items) await UnitOfWork.GetRepository<PurchaseInvoiceItem>().Remove(item.Id);
            foreach (var image in await UnitOfWork.GetRepository<PurchaseInvoiceImage>().GetAllWithSpec(new GetPurchaseInvoiceImagesSpec(model.Id)))
                await UnitOfWork.GetRepository<PurchaseInvoiceImage>().Remove(image.Id);
            foreach (var payment in await UnitOfWork.GetRepository<SupplierPayment>().GetAllWithSpec(new GetSupplierPaymentSpec(new PurchaseParams { PurchaseInvoiceId = model.Id })))
                await UnitOfWork.GetRepository<SupplierPayment>().Remove(payment.Id);
            // The products it brought are missing again
            foreach (var shortage in await UnitOfWork.GetRepository<Shortage>().GetAllWithSpec(new GetShortagesByInvoiceSpec(model.Id)))
            {
                shortage.ResolvedByInvoiceId = null;
                shortage.ResolvedAt = null;
                await UnitOfWork.GetRepository<Shortage>().Update(shortage);
            }
            await UnitOfWork.GetRepository<PurchaseInvoice>().Remove(model.Id);
            await UnitOfWork.Complete();
            await ProductService.RefreshCosts(lastCosts);
            await UnitOfWork.CommitTransactionAsync(cancellationToken);
            return BaseApiResponse<bool>.Success(true, "Deleted successfully");
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
