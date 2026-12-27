using Application.DTOs.Response;
using Application.DTOs.ShopSettings;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ShopSettings.Queries;

public class GetShopSettingQuery : IRequest<BaseApiResponse<ShopSettingDto>>;

public class GetShopSettingQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetShopSettingQueryHandler> Logger) : IRequestHandler<GetShopSettingQuery, BaseApiResponse<ShopSettingDto>>
{
    public async Task<BaseApiResponse<ShopSettingDto>> Handle(GetShopSettingQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting the shop settings");
        // The single row is created by the first migration
        var model = (await UnitOfWork.GetRepository<ShopSetting>().GetAll()).First();
        return BaseApiResponse<ShopSettingDto>.Success(ShopSettingDto.FromEntit(model));
    }
}
