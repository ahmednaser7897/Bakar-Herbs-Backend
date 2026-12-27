using Application.DTOs.Brands;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Brands;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Brands.Queries;

public class GetBrandByIdQuery(int id) : IRequest<BaseApiResponse<BrandDto>>
{
    public int Id { get; set; } = id;
}

public class GetBrandByIdQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetBrandByIdQueryHandler> Logger) : IRequestHandler<GetBrandByIdQuery, BaseApiResponse<BrandDto>>
{
    public async Task<BaseApiResponse<BrandDto>> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Brand), request.Id);
        var model = await UnitOfWork.GetRepository<Brand>().GetByIdWithSpec(new GetBrandSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Brand), request.Id);
        return BaseApiResponse<BrandDto>.Success(BrandDto.FromEntit(model));
    }
}
