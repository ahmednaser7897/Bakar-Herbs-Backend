using Application.DTOs.PurchaseReturns;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.PurchaseReturns;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.PurchaseReturns.Queries;

public class GetAllPurchaseReturnsQuery(PurchaseParams param) : IRequest<BaseApiResponse<List<PurchaseReturnDto>>>
{
    public PurchaseParams Param { get; set; } = param;
}

public class GetAllPurchaseReturnsQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllPurchaseReturnsQueryHandler> Logger) : IRequestHandler<GetAllPurchaseReturnsQuery, BaseApiResponse<List<PurchaseReturnDto>>>
{
    public async Task<BaseApiResponse<List<PurchaseReturnDto>>> Handle(GetAllPurchaseReturnsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(PurchaseReturn));
        var spec = new GetPurchaseReturnSpec(request.Param);
        var models = await UnitOfWork.GetRepository<PurchaseReturn>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<PurchaseReturn>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<PurchaseReturnDto>>.Success(data: [.. models.Select(x => PurchaseReturnDto.FromEntit(x, names))], pagination: pagination);
    }
}
