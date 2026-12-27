using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Products.Commands;

// Small changes from the list: stop or run a product, or mark its price as reviewed. null = leave as it is
public class PatchProductCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
    public bool? IsActive { get; set; }
    public bool? PriceReviewNeeded { get; set; }
}

public class PatchProductCommandHandler(IUnitOfWork UnitOfWork, ILogger<PatchProductCommandHandler> Logger) : IRequestHandler<PatchProductCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(PatchProductCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Patching {Entity} with Id {Id}", nameof(Product), request.Id);
        var model = await UnitOfWork.GetRepository<Product>().GetById(request.Id) ?? throw new NotFoundException(nameof(Product), request.Id);
        model.IsActive = request.IsActive ?? model.IsActive;
        model.PriceReviewNeeded = request.PriceReviewNeeded ?? model.PriceReviewNeeded;
        await UnitOfWork.GetRepository<Product>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
