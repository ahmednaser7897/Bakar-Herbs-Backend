using Domain.Specification.Offers;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Commands;

public class DeleteOfferCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteOfferCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteOfferCommandHandler> Logger) : IRequestHandler<DeleteOfferCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Offer), request.Id);
        var model = await UnitOfWork.GetRepository<Offer>().GetById(request.Id) ?? throw new NotFoundException(nameof(Offer), request.Id);
        foreach (var item in await UnitOfWork.GetRepository<OfferItem>().GetAllWithSpec(new GetOfferItemsSpec(model.Id)))
            await UnitOfWork.GetRepository<OfferItem>().Remove(item.Id);
        await UnitOfWork.GetRepository<Offer>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
