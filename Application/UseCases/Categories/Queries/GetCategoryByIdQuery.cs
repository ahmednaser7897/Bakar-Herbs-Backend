using Application.DTOs.Categories;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Categories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Categories.Queries;

public class GetCategoryByIdQuery(int id) : IRequest<BaseApiResponse<CategoryDto>>
{
    public int Id { get; set; } = id;
}

public class GetCategoryByIdQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetCategoryByIdQueryHandler> Logger) : IRequestHandler<GetCategoryByIdQuery, BaseApiResponse<CategoryDto>>
{
    public async Task<BaseApiResponse<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Category), request.Id);
        var model = await UnitOfWork.GetRepository<Category>().GetByIdWithSpec(new GetCategorySpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);
        return BaseApiResponse<CategoryDto>.Success(CategoryDto.FromEntit(model));
    }
}
