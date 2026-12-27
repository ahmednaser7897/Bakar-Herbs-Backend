using Application.DTOs.Offers;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Commands;

// Returns the new id
public class CreateOfferCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateOfferDto Dto { get; set; }
}

public class CreateOfferCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateOfferCommandHandler> Logger) : IRequestHandler<CreateOfferCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Offer));
        await OfferRules.Check(UnitOfWork, request.Dto);
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Offer>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
