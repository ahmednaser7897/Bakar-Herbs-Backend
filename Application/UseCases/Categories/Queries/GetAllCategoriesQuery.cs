using Application.DTOs.Categories;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Categories;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Categories.Queries;

public class GetAllCategoriesQuery(PaginationParams param) : IRequest<BaseApiResponse<List<CategoryDto>>>
{
    public PaginationParams Param { get; set; } = param;
}

public class GetAllCategoriesQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetAllCategoriesQueryHandler> Logger) : IRequestHandler<GetAllCategoriesQuery, BaseApiResponse<List<CategoryDto>>>
{
    public async Task<BaseApiResponse<List<CategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Category));
        var spec = new GetCategorySpec(request.Param);
        var models = await UnitOfWork.GetRepository<Category>().GetAllWithSpec(spec);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Category>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<CategoryDto>>.Success(data: [.. models.Select(x => CategoryDto.FromEntit(x))], pagination: pagination);
    }
}
