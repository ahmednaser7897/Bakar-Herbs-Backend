using Application.Services;
using Application.DTOs.Offers;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Offers;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Queries;

public class GetAllOffersQuery(OfferParams param) : IRequest<BaseApiResponse<List<OfferDto>>>
{
    public OfferParams Param { get; set; } = param;
}

public class GetAllOffersQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetAllOffersQueryHandler> Logger) : IRequestHandler<GetAllOffersQuery, BaseApiResponse<List<OfferDto>>>
{
    public async Task<BaseApiResponse<List<OfferDto>>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Offer));
        var spec = new GetOfferSpec(request.Param.At(ShopClock.Today));
        var models = await UnitOfWork.GetRepository<Offer>().GetAllWithSpec(spec);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Offer>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<OfferDto>>.Success(data: [.. models.Select(x => OfferDto.FromEntit(x))], pagination: pagination);
    }
}
