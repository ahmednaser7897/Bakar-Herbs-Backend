using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Offers.Commands;

// Stops an offer before its end date, or runs it again
public class SetOfferActiveCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
    public required bool IsActive { get; set; }
}

public class SetOfferActiveCommandHandler(IUnitOfWork UnitOfWork, ILogger<SetOfferActiveCommandHandler> Logger) : IRequestHandler<SetOfferActiveCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(SetOfferActiveCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Setting offer {Id} active to {IsActive}", request.Id, request.IsActive);
        var model = await UnitOfWork.GetRepository<Offer>().GetById(request.Id) ?? throw new NotFoundException(nameof(Offer), request.Id);
        model.IsActive = request.IsActive;
        await UnitOfWork.GetRepository<Offer>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
