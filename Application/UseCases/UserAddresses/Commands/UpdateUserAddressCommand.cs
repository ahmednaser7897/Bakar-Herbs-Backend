using Application.DTOs.Response;
using Application.DTOs.UserAddresses;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.UserAddresses.Commands;

public class UpdateUserAddressCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
    public required string UserId { get; set; }
    public required CreateUserAddressDto Dto { get; set; }
}

public class UpdateUserAddressCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateUserAddressCommandHandler> Logger) : IRequestHandler<UpdateUserAddressCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateUserAddressCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(UserAddress), request.Id);
        var model = await UserAddressRules.GetOwn(UnitOfWork, request.Id, request.UserId);
        UserAddressRules.Check(request.Dto);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        var updated = request.Dto.ToEntit(request.UserId);
        // The default changes by choosing another one, so there is always one
        updated.IsDefault = updated.IsDefault || model.IsDefault;
        if (updated.IsDefault) await UserAddressRules.ClearOtherDefaults(UnitOfWork, request.UserId, exceptId: model.Id);
        await UnitOfWork.GetRepository<UserAddress>().Update(updated);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
