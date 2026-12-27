using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class ResetPasswordCommand(ResetPasswordDto dto) : IRequest<BaseApiResponse<bool>>
{
    public ResetPasswordDto Dto { get; set; } = dto;
}

public class ResetPasswordCommandHandler(IAuthService Repository, ILogger<ResetPasswordCommandHandler> Logger) : IRequestHandler<ResetPasswordCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("ResetPassword in process");
        var value = await Repository.ResetPassword(request.Dto);
        return BaseApiResponse<bool>.Success(value, "Your password was changed");
    }
}
