using Application.DTOs.Products;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.Products;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Queries;

public class GetAllProductsQuery(ProductParams param) : IRequest<BaseApiResponse<List<ProductDto>>>
{
    public ProductParams Param { get; set; } = param;
}

public class GetAllProductsQueryHandler(IUnitOfWork UnitOfWork, IProductService ProductService, ILogger<GetAllProductsQueryHandler> Logger) : IRequestHandler<GetAllProductsQuery, BaseApiResponse<List<ProductDto>>>
{
    public async Task<BaseApiResponse<List<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Product));
        var spec = new GetProductSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Product>().GetAllWithSpec(spec);
        var offers = await ProductService.GetBestOffers(models);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Product>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<ProductDto>>.Success(data: [.. models.Select(x => ProductDto.FromEntit(x, offers.GetValueOrDefault(x.Id)))], pagination: pagination);
    }
}
