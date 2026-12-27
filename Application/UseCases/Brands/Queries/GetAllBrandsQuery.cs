using Application.DTOs.Brands;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Brands;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Brands.Queries;

public class GetAllBrandsQuery(PaginationParams param) : IRequest<BaseApiResponse<List<BrandDto>>>
{
    public PaginationParams Param { get; set; } = param;
}

public class GetAllBrandsQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetAllBrandsQueryHandler> Logger) : IRequestHandler<GetAllBrandsQuery, BaseApiResponse<List<BrandDto>>>
{
    public async Task<BaseApiResponse<List<BrandDto>>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Brand));
        var spec = new GetBrandSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Brand>().GetAllWithSpec(spec);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Brand>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<BrandDto>>.Success(data: [.. models.Select(x => BrandDto.FromEntit(x))], pagination: pagination);
    }
}
