using Application.DTOs.ProductUnits;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ProductUnits.Commands;

// Returns the new id
public class CreateProductUnitCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateProductUnitDto Dto { get; set; }
}

public class CreateProductUnitCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateProductUnitCommandHandler> Logger) : IRequestHandler<CreateProductUnitCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateProductUnitCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(ProductUnit));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<ProductUnit>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
