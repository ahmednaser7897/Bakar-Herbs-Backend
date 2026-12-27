using Application.DTOs.PurchaseInvoices;
using Application.InterfacesServices;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Shortages;

namespace Application.UseCases.PurchaseInvoices;

// Steps shared by create and update
public static class PurchaseInvoiceRules
{
    // What is left = total - payments - (returns - money that came back)
    public static async Task<decimal> GetRemaining(IUnitOfWork unitOfWork, PurchaseInvoice invoice, int exceptPaymentId = 0, int exceptReturnId = 0)
    {
        var paid = await unitOfWork.GetRepository<SupplierPayment>().Sum(x => x.PurchaseInvoiceId == invoice.Id && x.Id != exceptPaymentId, x => x.Amount);
        var returned = await unitOfWork.GetRepository<PurchaseReturn>().Sum(x => x.PurchaseInvoiceId == invoice.Id && x.Id != exceptReturnId, x => x.Total - x.RefundAmount);
        return invoice.Total - paid - returned;
    }

    public static async Task<PurchaseInvoice> Build(IUnitOfWork unitOfWork, IProductService productService, CreatePurchaseInvoiceDto dto)
    {
        if (dto.SupplierId is int supplierId)
            _ = await unitOfWork.GetRepository<Supplier>().GetById(supplierId) ?? throw new NotFoundException(nameof(Supplier), supplierId);

        var items = new List<PurchaseInvoiceItem>();
        if (dto.IsOpeningBalance)
        {
            if (dto.SupplierId == null) throw new BadRequestException("Choose the supplier");
            if (dto.OpeningTotal <= 0) throw new BadRequestException("The amount must be greater than zero");
        }
        else
        {
            if (dto.Items.Count == 0) throw new BadRequestException("Add one product at least");
            foreach (var line in dto.Items)
            {
                var unit = await productService.GetLineUnit(line.ProductId, line.ProductPackId);
                items.Add(new PurchaseInvoiceItem
                {
                    ProductId = line.ProductId,
                    ProductPackId = line.ProductPackId,
                    UnitName = unit.Name,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    BaseQuantity = PricingCalculator.Quantity(line.Quantity * unit.BaseQuantity),
                    // The price of a carton gives the cost of one bottle
                    BaseUnitCost = PricingCalculator.Cost(line.UnitPrice / unit.BaseQuantity),
                    LineTotal = PricingCalculator.Money(line.Quantity * line.UnitPrice),
                    ExpiryDate = line.ExpiryDate,
                });
            }
        }
        var subtotal = dto.IsOpeningBalance ? dto.OpeningTotal : items.Sum(x => x.LineTotal);
        if (dto.DiscountAmount > subtotal) throw new BadRequestException("The discount is more than the total");
        return new PurchaseInvoice
        {
            Id = dto.Id,
            SupplierId = dto.SupplierId,
            InvoiceDate = dto.InvoiceDate!.Value,
            DiscountAmount = dto.DiscountAmount,
            Total = subtotal - dto.DiscountAmount,
            IsOpeningBalance = dto.IsOpeningBalance,
            Notes = dto.Notes,
            Items = items,
        };
    }

    // A product that was bought is no longer missing
    public static async Task ResolveShortages(IUnitOfWork unitOfWork, int invoiceId, List<int> productIds)
    {
        var repository = unitOfWork.GetRepository<Shortage>();
        foreach (var shortage in await repository.GetAllWithSpec(new GetOpenShortagesByProductsSpec(productIds)))
        {
            shortage.ResolvedAt = DateTimeOffset.UtcNow;
            shortage.ResolvedByInvoiceId = invoiceId;
            await repository.Update(shortage);
        }
        await unitOfWork.Complete();
    }
}
