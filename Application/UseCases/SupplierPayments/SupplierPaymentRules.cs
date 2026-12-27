using Application.DTOs.SupplierPayments;
using Application.UseCases.PurchaseInvoices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.SupplierPayments;

public static class SupplierPaymentRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateSupplierPaymentDto dto)
    {
        if (dto.PurchaseInvoiceId is int invoiceId)
        {
            var invoice = await unitOfWork.GetRepository<PurchaseInvoice>().GetById(invoiceId) ?? throw new NotFoundException(nameof(PurchaseInvoice), invoiceId);
            if (dto.Amount > await PurchaseInvoiceRules.GetRemaining(unitOfWork, invoice, exceptPaymentId: dto.Id))
                throw new BadRequestException("The amount is more than what is left on this order");
            // The supplier always follows the invoice
            dto.SupplierId = invoice.SupplierId;
            return;
        }
        if (dto.SupplierId is not int supplierId) throw new BadRequestException("Choose the supplier");
        _ = await unitOfWork.GetRepository<Supplier>().GetById(supplierId) ?? throw new NotFoundException(nameof(Supplier), supplierId);
    }
}
