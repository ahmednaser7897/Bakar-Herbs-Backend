using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class ChangePasswordCommand(string userId, ChangePasswordDto dto) : IRequest<BaseApiResponse<LoginResponseDto>>
{
    public string UserId { get; set; } = userId;
    public ChangePasswordDto Dto { get; set; } = dto;
}

public class ChangePasswordCommandHandler(IAuthService Repository, ILogger<ChangePasswordCommandHandler> Logger) : IRequestHandler<ChangePasswordCommand, BaseApiResponse<LoginResponseDto>>
{
    public async Task<BaseApiResponse<LoginResponseDto>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("ChangePassword in process");
        var value = await Repository.ChangePassword(request.UserId, request.Dto);
        return BaseApiResponse<LoginResponseDto>.Success(value, "Your password was changed");
    }
}
