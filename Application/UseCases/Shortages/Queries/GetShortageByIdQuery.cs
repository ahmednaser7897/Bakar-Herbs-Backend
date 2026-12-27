using Application.DTOs.Response;
using Application.DTOs.Shortages;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Shortages;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Queries;

public class GetShortageByIdQuery(int id) : IRequest<BaseApiResponse<ShortageDto>>
{
    public int Id { get; set; } = id;
}

public class GetShortageByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetShortageByIdQueryHandler> Logger) : IRequestHandler<GetShortageByIdQuery, BaseApiResponse<ShortageDto>>
{
    public async Task<BaseApiResponse<ShortageDto>> Handle(GetShortageByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Shortage), request.Id);
        var model = await UnitOfWork.GetRepository<Shortage>().GetByIdWithSpec(new GetShortageSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Shortage), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<ShortageDto>.Success(ShortageDto.FromEntit(model, names));
    }
}
