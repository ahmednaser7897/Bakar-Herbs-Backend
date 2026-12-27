using Application.DTOs.Response;
using Application.DTOs.Shortages;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Params;
using Domain.Specification.Shortages;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Queries;

public class GetAllShortagesQuery(ShortageParams param) : IRequest<BaseApiResponse<List<ShortageDto>>>
{
    public ShortageParams Param { get; set; } = param;
}

public class GetAllShortagesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllShortagesQueryHandler> Logger) : IRequestHandler<GetAllShortagesQuery, BaseApiResponse<List<ShortageDto>>>
{
    public async Task<BaseApiResponse<List<ShortageDto>>> Handle(GetAllShortagesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Shortage));
        var spec = new GetShortageSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Shortage>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Shortage>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<ShortageDto>>.Success(data: [.. models.Select(x => ShortageDto.FromEntit(x, names))], pagination: pagination);
    }
}
