using Application.DTOs.DailySales;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.DailySales;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.DailySales.Queries;

public class GetDailySaleByIdQuery(int id) : IRequest<BaseApiResponse<DailySaleDto>>
{
    public int Id { get; set; } = id;
}

public class GetDailySaleByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetDailySaleByIdQueryHandler> Logger) : IRequestHandler<GetDailySaleByIdQuery, BaseApiResponse<DailySaleDto>>
{
    public async Task<BaseApiResponse<DailySaleDto>> Handle(GetDailySaleByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(DailySale), request.Id);
        var model = await UnitOfWork.GetRepository<DailySale>().GetByIdWithSpec(new GetDailySaleSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(DailySale), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<DailySaleDto>.Success(DailySaleDto.FromEntit(model, names));
    }
}
