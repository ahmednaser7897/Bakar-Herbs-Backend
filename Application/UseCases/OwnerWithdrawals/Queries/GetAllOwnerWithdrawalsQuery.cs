using Application.DTOs.OwnerWithdrawals;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.OwnerWithdrawals;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.OwnerWithdrawals.Queries;

public class GetAllOwnerWithdrawalsQuery(DateRangeParams param) : IRequest<BaseApiResponse<List<OwnerWithdrawalDto>>>
{
    public DateRangeParams Param { get; set; } = param;
}

public class GetAllOwnerWithdrawalsQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllOwnerWithdrawalsQueryHandler> Logger) : IRequestHandler<GetAllOwnerWithdrawalsQuery, BaseApiResponse<List<OwnerWithdrawalDto>>>
{
    public async Task<BaseApiResponse<List<OwnerWithdrawalDto>>> Handle(GetAllOwnerWithdrawalsQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(OwnerWithdrawal));
        var spec = new GetOwnerWithdrawalSpec(request.Param);
        var models = await UnitOfWork.GetRepository<OwnerWithdrawal>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<OwnerWithdrawal>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<OwnerWithdrawalDto>>.Success(data: [.. models.Select(x => OwnerWithdrawalDto.FromEntit(x, names))], pagination: pagination);
    }
}
