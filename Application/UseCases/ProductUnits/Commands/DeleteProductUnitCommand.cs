using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ProductUnits.Commands;

public class DeleteProductUnitCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteProductUnitCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteProductUnitCommandHandler> Logger) : IRequestHandler<DeleteProductUnitCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteProductUnitCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(ProductUnit), request.Id);
        var model = await UnitOfWork.GetRepository<ProductUnit>().GetById(request.Id) ?? throw new NotFoundException(nameof(ProductUnit), request.Id);
        if (await UnitOfWork.GetRepository<Product>().Any(x => x.BaseUnitId == model.Id) || await UnitOfWork.GetRepository<ProductPack>().Any(x => x.UnitId == model.Id) || await UnitOfWork.GetRepository<Shortage>().Any(x => x.UnitId == model.Id))
            throw new BadRequestException("It is used in other records, so it can't be deleted");
        await UnitOfWork.GetRepository<ProductUnit>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
