using Application.DTOs.Offers;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Offers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Queries;

public class GetOfferByIdQuery(int id) : IRequest<BaseApiResponse<OfferDto>>
{
    public int Id { get; set; } = id;
}

public class GetOfferByIdQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetOfferByIdQueryHandler> Logger) : IRequestHandler<GetOfferByIdQuery, BaseApiResponse<OfferDto>>
{
    public async Task<BaseApiResponse<OfferDto>> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Offer), request.Id);
        var model = await UnitOfWork.GetRepository<Offer>().GetByIdWithSpec(new GetOfferSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Offer), request.Id);
        return BaseApiResponse<OfferDto>.Success(OfferDto.FromEntit(model));
    }
}
