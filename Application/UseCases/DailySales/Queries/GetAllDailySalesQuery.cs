using Application.DTOs.DailySales;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.DailySales;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.DailySales.Queries;

public class GetAllDailySalesQuery(DateRangeParams param) : IRequest<BaseApiResponse<List<DailySaleDto>>>
{
    public DateRangeParams Param { get; set; } = param;
}

public class GetAllDailySalesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllDailySalesQueryHandler> Logger) : IRequestHandler<GetAllDailySalesQuery, BaseApiResponse<List<DailySaleDto>>>
{
    public async Task<BaseApiResponse<List<DailySaleDto>>> Handle(GetAllDailySalesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(DailySale));
        var spec = new GetDailySaleSpec(request.Param);
        var models = await UnitOfWork.GetRepository<DailySale>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<DailySale>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<DailySaleDto>>.Success(data: [.. models.Select(x => DailySaleDto.FromEntit(x, names))], pagination: pagination);
    }
}
