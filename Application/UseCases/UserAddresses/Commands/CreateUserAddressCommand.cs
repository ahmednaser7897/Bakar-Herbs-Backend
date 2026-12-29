using Application.DTOs.Response;
using Application.DTOs.UserAddresses;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.UserAddresses.Commands;

// Returns the new id
public class CreateUserAddressCommand : IRequest<BaseApiResponse<int>>
{
    public required string UserId { get; set; }
    public required CreateUserAddressDto Dto { get; set; }
}

public class CreateUserAddressCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateUserAddressCommandHandler> Logger) : IRequestHandler<CreateUserAddressCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateUserAddressCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(UserAddress));
        UserAddressRules.Check(request.Dto);
        var repository = UnitOfWork.GetRepository<UserAddress>();
        var model = request.Dto.ToEntit(request.UserId);
        // The first address is always the default
        model.IsDefault = model.IsDefault || !await repository.Any(x => x.UserId == request.UserId);
        if (model.IsDefault) await UserAddressRules.ClearOtherDefaults(UnitOfWork, request.UserId, exceptId: 0);
        await repository.Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
