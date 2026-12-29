using Application.DTOs.PurchaseInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseInvoices.Commands;

public class CreatePurchaseInvoiceCommand : IRequest<BaseApiResponse<SavePurchaseResultDto>>
{
    public required CreatePurchaseInvoiceDto Dto { get; set; }
}

public class CreatePurchaseInvoiceCommandHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<CreatePurchaseInvoiceCommandHandler> Logger) : IRequestHandler<CreatePurchaseInvoiceCommand, BaseApiResponse<SavePurchaseResultDto>>
{
    public async Task<BaseApiResponse<SavePurchaseResultDto>> Handle(CreatePurchaseInvoiceCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        Logger.LogInformation("Creating {Entity} with {Count} items", nameof(PurchaseInvoice), dto.Items.Count);
        var model = await PurchaseInvoiceRules.Build(UnitOfWork, ProductService, dto);
        if (dto.PaidAmount > model.Total) throw new BadRequestException("The paid amount is more than the total");
        if (dto.PaidAmount < model.Total && model.SupplierId == null) throw new BadRequestException("An invoice with money left must have a supplier");
        model.Images = [.. dto.ImageUrls.Select(x => new PurchaseInvoiceImage { Url = x })];
        List<int> productIds = [.. dto.Items.Select(x => x.ProductId)];
        var lastCosts = await ProductService.GetLastCosts(productIds);
        await UnitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await UnitOfWork.GetRepository<PurchaseInvoice>().Add(model);
            await UnitOfWork.Complete();
            if (dto.PaidAmount > 0)
            {
                await UnitOfWork.GetRepository<SupplierPayment>().Add(new SupplierPayment
                {
                    SupplierId = model.SupplierId,
                    PurchaseInvoiceId = model.Id,
                    Amount = dto.PaidAmount,
                    Method = dto.PaymentMethod,
                    PaidAt = model.InvoiceDate,
                });
                await UnitOfWork.Complete();
            }
            await PurchaseInvoiceRules.ResolveShortages(UnitOfWork, model.Id, productIds);
            var alerts = await ProductService.RefreshCosts(lastCosts);
            await ProductService.SavePrices(dto.Items, alerts);
            await UnitOfWork.CommitTransactionAsync(cancellationToken);
            return BaseApiResponse<SavePurchaseResultDto>.Success(new SavePurchaseResultDto { Id = model.Id, CostAlerts = alerts }, "Saved successfully");
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
