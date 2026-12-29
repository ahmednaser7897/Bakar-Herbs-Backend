using Application.DTOs.PurchaseInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;
using Domain.Specification.Params;
using Domain.Specification.PurchaseInvoices;
using Domain.Specification.PurchaseReturns;
using Domain.Specification.SupplierPayments;

namespace Application.UseCases.PurchaseInvoices.Commands;

// Payments aren't touched here: they have their own screen
public class UpdatePurchaseInvoiceCommand : IRequest<BaseApiResponse<SavePurchaseResultDto>>
{
    public required CreatePurchaseInvoiceDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdatePurchaseInvoiceCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<UpdatePurchaseInvoiceCommandHandler> Logger) : IRequestHandler<UpdatePurchaseInvoiceCommand, BaseApiResponse<SavePurchaseResultDto>>
{
    public async Task<BaseApiResponse<SavePurchaseResultDto>> Handle(UpdatePurchaseInvoiceCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(PurchaseInvoice), request.Id);
        var old = await UnitOfWork.GetRepository<PurchaseInvoice>().GetById(request.Id) ?? throw new NotFoundException(nameof(PurchaseInvoice), request.Id);
        request.Dto.Id = old.Id;
        request.Dto.IsOpeningBalance = old.IsOpeningBalance;
        var model = await PurchaseInvoiceRules.Build(UnitOfWork, ProductService, request.Dto);

        var returns = await UnitOfWork.GetRepository<PurchaseReturn>().GetAllWithSpec(new GetPurchaseReturnSpec(new PurchaseParams { PurchaseInvoiceId = old.Id }));
        foreach (var returned in returns.SelectMany(x => x.Items).GroupBy(x => x.ProductId))
        {
            if (returned.Sum(x => x.BaseQuantity) > model.Items.Where(x => x.ProductId == returned.Key).Sum(x => x.BaseQuantity))
                throw new BadRequestException("The quantity is less than what was returned from this order");
        }
        var remaining = await PurchaseInvoiceRules.GetRemaining(UnitOfWork, model);
        if (remaining < 0 && returns.Count == 0) throw new BadRequestException("The paid amount is more than the total");
        if (remaining != 0 && model.SupplierId == null) throw new BadRequestException("An invoice with money left must have a supplier");

        var itemRepository = UnitOfWork.GetRepository<PurchaseInvoiceItem>();
        var imageRepository = UnitOfWork.GetRepository<PurchaseInvoiceImage>();
        var oldItems = await itemRepository.GetAllWithSpec(new GetPurchaseInvoiceItemsSpec(old.Id));
        var newItems = model.Items.ToList();
        model.Items = [];
        var lastCosts = await ProductService.GetLastCosts(oldItems.Concat(newItems).Select(x => x.ProductId));
        await UnitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await UnitOfWork.GetRepository<PurchaseInvoice>().Update(model);
            // The lines are replaced
            foreach (var item in oldItems) await itemRepository.Remove(item.Id);
            foreach (var image in await imageRepository.GetAllWithSpec(new GetPurchaseInvoiceImagesSpec(old.Id))) await imageRepository.Remove(image.Id);
            await UnitOfWork.Complete();
            foreach (var item in newItems)
            {
                item.PurchaseInvoiceId = old.Id;
                // Keep "I dealt with this expiry date" for a line that didn't change
                item.ExpiryHandled = oldItems.Any(x => x.ProductId == item.ProductId && x.ExpiryDate == item.ExpiryDate && x.ExpiryHandled);
                await itemRepository.Add(item);
            }
            foreach (var url in request.Dto.ImageUrls) await imageRepository.Add(new PurchaseInvoiceImage { PurchaseInvoiceId = old.Id, Url = url });
            await UnitOfWork.Complete();
            if (model.SupplierId != old.SupplierId) await MoveToSupplier(old.Id, model.SupplierId, returns);

            await PurchaseInvoiceRules.ResolveShortages(UnitOfWork, old.Id, [.. newItems.Select(x => x.ProductId)]);
            var alerts = await ProductService.RefreshCosts(lastCosts);
            await ProductService.SavePrices(request.Dto.Items, alerts);
            await UnitOfWork.CommitTransactionAsync(cancellationToken);
            return BaseApiResponse<SavePurchaseResultDto>.Success(new SavePurchaseResultDto { Id = old.Id, CostAlerts = alerts }, "Updated successfully");
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    // The payments and returns of an invoice always belong to its supplier
    private async Task MoveToSupplier(int invoiceId, int? supplierId, IReadOnlyList<PurchaseReturn> returns)
    {
        var payments = await UnitOfWork.GetRepository<SupplierPayment>().GetAllWithSpec(new GetSupplierPaymentSpec(new PurchaseParams { PurchaseInvoiceId = invoiceId }));
        foreach (var id in payments.Select(x => x.Id))
        {
            var payment = (await UnitOfWork.GetRepository<SupplierPayment>().GetById(id))!;
            payment.SupplierId = supplierId;
            await UnitOfWork.GetRepository<SupplierPayment>().Update(payment);
        }
        foreach (var id in returns.Select(x => x.Id))
        {
            var model = (await UnitOfWork.GetRepository<PurchaseReturn>().GetById(id))!;
            model.SupplierId = supplierId;
            await UnitOfWork.GetRepository<PurchaseReturn>().Update(model);
        }
        await UnitOfWork.Complete();
    }
}
