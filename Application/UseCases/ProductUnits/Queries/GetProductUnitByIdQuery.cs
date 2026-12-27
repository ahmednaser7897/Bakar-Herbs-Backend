using Application.DTOs.ProductUnits;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.ProductUnits;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ProductUnits.Queries;

public class GetProductUnitByIdQuery(int id) : IRequest<BaseApiResponse<ProductUnitDto>>
{
    public int Id { get; set; } = id;
}

public class GetProductUnitByIdQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetProductUnitByIdQueryHandler> Logger) : IRequestHandler<GetProductUnitByIdQuery, BaseApiResponse<ProductUnitDto>>
{
    public async Task<BaseApiResponse<ProductUnitDto>> Handle(GetProductUnitByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(ProductUnit), request.Id);
        var model = await UnitOfWork.GetRepository<ProductUnit>().GetByIdWithSpec(new GetProductUnitSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(ProductUnit), request.Id);
        return BaseApiResponse<ProductUnitDto>.Success(ProductUnitDto.FromEntit(model));
    }
}
