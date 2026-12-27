using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Brands.Commands;

public class DeleteBrandCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteBrandCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteBrandCommandHandler> Logger) : IRequestHandler<DeleteBrandCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Brand), request.Id);
        var model = await UnitOfWork.GetRepository<Brand>().GetById(request.Id) ?? throw new NotFoundException(nameof(Brand), request.Id);
        if (await UnitOfWork.GetRepository<Product>().Any(x => x.BrandId == model.Id))
            throw new BadRequestException("It is used in other records, so it can't be deleted");
        await UnitOfWork.GetRepository<Brand>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
