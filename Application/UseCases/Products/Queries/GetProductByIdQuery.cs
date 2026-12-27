using Application.DTOs.Products;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Products;
using Domain.Specification.PurchaseInvoices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Queries;

public class GetProductByIdQuery(int id) : IRequest<BaseApiResponse<ProductDto>>
{
    public int Id { get; set; } = id;
}

public class GetProductByIdQueryHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<GetProductByIdQueryHandler> Logger) : IRequestHandler<GetProductByIdQuery, BaseApiResponse<ProductDto>>
{
    public async Task<BaseApiResponse<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Product), request.Id);
        var model = await UnitOfWork.GetRepository<Product>().GetByIdWithSpec(new GetProductSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Product), request.Id);
        var offers = await ProductService.GetBestOffers([model]);
        var last = (await UnitOfWork.GetRepository<PurchaseInvoiceItem>().GetAllWithSpec(new GetLastPurchaseItemSpec(model.Id))).FirstOrDefault();
        return BaseApiResponse<ProductDto>.Success(ProductDto.FromEntit(model, offers.GetValueOrDefault(model.Id), last == null ? null : LastPurchaseDto.FromEntit(last)));
    }
}
