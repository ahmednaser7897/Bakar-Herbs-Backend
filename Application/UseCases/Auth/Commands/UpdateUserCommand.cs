using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class UpdateUserCommand(string userId, UpdateUserDto dto) : IRequest<BaseApiResponse<bool>>
{
    public string UserId { get; set; } = userId;
    public UpdateUserDto Dto { get; set; } = dto;
}

public class UpdateUserCommandHandler(IAuthService Repository, ILogger<UpdateUserCommandHandler> Logger) : IRequestHandler<UpdateUserCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("UpdateUser in process");
        var value = await Repository.UpdateUser(request.UserId, request.Dto);
        return BaseApiResponse<bool>.Success(value, "Updated successfully");
    }
}
