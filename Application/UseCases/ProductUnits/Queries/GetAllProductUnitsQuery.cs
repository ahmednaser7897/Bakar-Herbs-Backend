using Application.DTOs.ProductUnits;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.ProductUnits;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ProductUnits.Queries;

public class GetAllProductUnitsQuery(PaginationParams param) : IRequest<BaseApiResponse<List<ProductUnitDto>>>
{
    public PaginationParams Param { get; set; } = param;
}

public class GetAllProductUnitsQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetAllProductUnitsQueryHandler> Logger) : IRequestHandler<GetAllProductUnitsQuery, BaseApiResponse<List<ProductUnitDto>>>
{
    public async Task<BaseApiResponse<List<ProductUnitDto>>> Handle(GetAllProductUnitsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(ProductUnit));
        var spec = new GetProductUnitSpec(request.Param);
        var models = await UnitOfWork.GetRepository<ProductUnit>().GetAllWithSpec(spec);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<ProductUnit>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<ProductUnitDto>>.Success(data: [.. models.Select(x => ProductUnitDto.FromEntit(x))], pagination: pagination);
    }
}
