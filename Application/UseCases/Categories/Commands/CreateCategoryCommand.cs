using Application.DTOs.Categories;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Categories.Commands;

// Returns the new id
public class CreateCategoryCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateCategoryDto Dto { get; set; }
}

public class CreateCategoryCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateCategoryCommandHandler> Logger) : IRequestHandler<CreateCategoryCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Category));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Category>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
