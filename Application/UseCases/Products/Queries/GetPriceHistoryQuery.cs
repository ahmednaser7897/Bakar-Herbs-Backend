using Application.DTOs.Products;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.PurchaseInvoices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Queries;

// How the purchase cost of a product changed, newest first. It is read from the invoices, so there is no table for it
public class GetPriceHistoryQuery(int productId) : IRequest<BaseApiResponse<List<LastPurchaseDto>>>
{
    public int ProductId { get; set; } = productId;
}

public class GetPriceHistoryQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetPriceHistoryQueryHandler> Logger) : IRequestHandler<GetPriceHistoryQuery, BaseApiResponse<List<LastPurchaseDto>>>
{
    public async Task<BaseApiResponse<List<LastPurchaseDto>>> Handle(GetPriceHistoryQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting the price history of product {Id}", request.ProductId);
        var models = await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetAllWithSpec(new GetLastPurchaseItemSpec(request.ProductId, count: 100));
        return BaseApiResponse<List<LastPurchaseDto>>.Success([.. models.Select(LastPurchaseDto.FromEntit)]);
    }
}
