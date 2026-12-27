using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Commands;

public class DeleteProductCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteProductCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteProductCommandHandler> Logger) : IRequestHandler<DeleteProductCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Product), request.Id);
        var model = await UnitOfWork.GetRepository<Product>().GetById(request.Id) ?? throw new NotFoundException(nameof(Product), request.Id);
        if (await UnitOfWork.GetRepository<PurchaseInvoiceItem>().Any(x => x.ProductId == model.Id) || await UnitOfWork.GetRepository<PurchaseReturnItem>().Any(x => x.ProductId == model.Id) || await UnitOfWork.GetRepository<CustomerInvoiceItem>().Any(x => x.ProductId == model.Id) || await UnitOfWork.GetRepository<OfferItem>().Any(x => x.ProductId == model.Id) || await UnitOfWork.GetRepository<Shortage>().Any(x => x.ProductId == model.Id))
            throw new BadRequestException("It is used in other records. Stop it instead of deleting it");
        await UnitOfWork.GetRepository<Product>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
