using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Categories.Commands;

public class DeleteCategoryCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteCategoryCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteCategoryCommandHandler> Logger) : IRequestHandler<DeleteCategoryCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Category), request.Id);
        var model = await UnitOfWork.GetRepository<Category>().GetById(request.Id) ?? throw new NotFoundException(nameof(Category), request.Id);
        if (await UnitOfWork.GetRepository<Product>().Any(x => x.CategoryId == model.Id))
            throw new BadRequestException("It is used in other records, so it can't be deleted");
        await UnitOfWork.GetRepository<Category>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
