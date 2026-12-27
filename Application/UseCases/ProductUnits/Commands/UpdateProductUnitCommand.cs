using Application.DTOs.ProductUnits;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ProductUnits.Commands;

public class UpdateProductUnitCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateProductUnitDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateProductUnitCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateProductUnitCommandHandler> Logger) : IRequestHandler<UpdateProductUnitCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateProductUnitCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(ProductUnit), request.Id);
        var model = await UnitOfWork.GetRepository<ProductUnit>().GetById(request.Id) ?? throw new NotFoundException(nameof(ProductUnit), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<ProductUnit>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
