using Application.DTOs.PurchaseReturns;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.PurchaseReturns;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseReturns.Queries;

public class GetPurchaseReturnByIdQuery(int id) : IRequest<BaseApiResponse<PurchaseReturnDto>>
{
    public int Id { get; set; } = id;
}

public class GetPurchaseReturnByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetPurchaseReturnByIdQueryHandler> Logger) : IRequestHandler<GetPurchaseReturnByIdQuery, BaseApiResponse<PurchaseReturnDto>>
{
    public async Task<BaseApiResponse<PurchaseReturnDto>> Handle(GetPurchaseReturnByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(PurchaseReturn), request.Id);
        var model = await UnitOfWork.GetRepository<PurchaseReturn>().GetByIdWithSpec(new GetPurchaseReturnSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(PurchaseReturn), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<PurchaseReturnDto>.Success(PurchaseReturnDto.FromEntit(model, names));
    }
}
