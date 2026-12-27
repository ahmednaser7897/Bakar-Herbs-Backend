using Application.DTOs.Response;
using Application.DTOs.ShopSettings;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ShopSettings.Commands;

public class UpdateShopSettingCommand : IRequest<BaseApiResponse<bool>>
{
    public required ShopSettingDto Dto { get; set; }
}

public class UpdateShopSettingCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateShopSettingCommandHandler> Logger) : IRequestHandler<UpdateShopSettingCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateShopSettingCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating the shop settings");
        var model = (await UnitOfWork.GetRepository<ShopSetting>().GetAll()).First();
        model.ShopName = request.Dto.ShopName.Trim();
        model.Phone = request.Dto.Phone;
        model.Address = request.Dto.Address;
        model.ExpiryAlertDays = request.Dto.ExpiryAlertDays;
        await UnitOfWork.GetRepository<ShopSetting>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
