using Domain.Specification.Offers;
using Application.DTOs.Offers;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Commands;

public class UpdateOfferCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateOfferDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateOfferCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateOfferCommandHandler> Logger) : IRequestHandler<UpdateOfferCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Offer), request.Id);
        var model = await UnitOfWork.GetRepository<Offer>().GetById(request.Id) ?? throw new NotFoundException(nameof(Offer), request.Id);
        request.Dto.Id = model.Id;
        await OfferRules.Check(UnitOfWork, request.Dto);
        // The old lines are removed; the new ones have no Id, so EF adds them with the parent
        foreach (var item in await UnitOfWork.GetRepository<OfferItem>().GetAllWithSpec(new GetOfferItemsSpec(model.Id)))
            await UnitOfWork.GetRepository<OfferItem>().Remove(item.Id);
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Offer>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
