using Application.DTOs.PurchaseReturns;
using Application.InterfacesServices;
using Application.Services;
using Application.UseCases.PurchaseInvoices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.PurchaseReturns;

public static class PurchaseReturnRules
{
    public static async Task<PurchaseReturn> Build(IUnitOfWork unitOfWork, IProductService productService, CreatePurchaseReturnDto dto)
    {
        if (dto.Items.Count == 0) throw new BadRequestException("Add one product at least");
        var items = new List<PurchaseReturnItem>();
        foreach (var line in dto.Items)
        {
            var unit = await productService.GetLineUnit(line.ProductId, line.ProductPackId);
            items.Add(new PurchaseReturnItem
            {
                ProductId = line.ProductId,
                ProductPackId = line.ProductPackId,
                UnitName = unit.Name,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                BaseQuantity = PricingCalculator.Quantity(line.Quantity * unit.BaseQuantity),
                LineTotal = PricingCalculator.Money(line.Quantity * line.UnitPrice),
            });
        }
        var model = new PurchaseReturn
        {
            Id = dto.Id,
            SupplierId = dto.SupplierId,
            PurchaseInvoiceId = dto.PurchaseInvoiceId,
            ReturnDate = dto.ReturnDate!.Value,
            Total = items.Sum(x => x.LineTotal),
            RefundAmount = dto.RefundAmount,
            RefundMethod = dto.RefundAmount > 0 ? dto.RefundMethod ?? throw new BadRequestException("Choose how the money came back") : null,
            Notes = dto.Notes,
            Items = items,
        };
        if (model.RefundAmount > model.Total) throw new BadRequestException("The money that came back is more than the value of the return");

        if (dto.PurchaseInvoiceId is int invoiceId)
        {
            var invoice = await unitOfWork.GetRepository<PurchaseInvoice>().GetById(invoiceId) ?? throw new NotFoundException(nameof(PurchaseInvoice), invoiceId);
            model.SupplierId = invoice.SupplierId;
            foreach (var group in items.GroupBy(x => x.ProductId))
            {
                var bought = await unitOfWork.GetRepository<PurchaseInvoiceItem>().Sum(x => x.PurchaseInvoiceId == invoiceId && x.ProductId == group.Key, x => x.BaseQuantity);
                var returned = await unitOfWork.GetRepository<PurchaseReturnItem>().Sum(
                    x => x.PurchaseReturn.PurchaseInvoiceId == invoiceId && x.ProductId == group.Key && x.PurchaseReturnId != dto.Id, x => x.BaseQuantity);
                if (group.Sum(x => x.BaseQuantity) > bought - returned) throw new BadRequestException("The returned quantity is more than what was bought in this order");
            }
            // Without a supplier there is no account to keep the difference in
            var remaining = await PurchaseInvoiceRules.GetRemaining(unitOfWork, invoice, exceptReturnId: dto.Id);
            if (invoice.SupplierId == null && model.Total - model.RefundAmount > remaining)
                throw new BadRequestException("This order has no supplier, so the full value must come back as money");
            return model;
        }
        if (dto.SupplierId is not int supplierId) throw new BadRequestException("Choose the supplier");
        _ = await unitOfWork.GetRepository<Supplier>().GetById(supplierId) ?? throw new NotFoundException(nameof(Supplier), supplierId);
        return model;
    }
}
