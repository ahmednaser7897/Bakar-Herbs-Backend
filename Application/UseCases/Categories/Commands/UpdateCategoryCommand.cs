using Application.DTOs.Categories;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Categories.Commands;

public class UpdateCategoryCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateCategoryDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateCategoryCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateCategoryCommandHandler> Logger) : IRequestHandler<UpdateCategoryCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Category), request.Id);
        var model = await UnitOfWork.GetRepository<Category>().GetById(request.Id) ?? throw new NotFoundException(nameof(Category), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Category>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
