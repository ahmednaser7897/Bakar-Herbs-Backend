using Application.DTOs.OwnerWithdrawals;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.OwnerWithdrawals;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.OwnerWithdrawals.Queries;

public class GetOwnerWithdrawalByIdQuery(int id) : IRequest<BaseApiResponse<OwnerWithdrawalDto>>
{
    public int Id { get; set; } = id;
}

public class GetOwnerWithdrawalByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetOwnerWithdrawalByIdQueryHandler> Logger) : IRequestHandler<GetOwnerWithdrawalByIdQuery, BaseApiResponse<OwnerWithdrawalDto>>
{
    public async Task<BaseApiResponse<OwnerWithdrawalDto>> Handle(GetOwnerWithdrawalByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(OwnerWithdrawal), request.Id);
        var model = await UnitOfWork.GetRepository<OwnerWithdrawal>().GetByIdWithSpec(new GetOwnerWithdrawalSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(OwnerWithdrawal), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<OwnerWithdrawalDto>.Success(OwnerWithdrawalDto.FromEntit(model, names));
    }
}
