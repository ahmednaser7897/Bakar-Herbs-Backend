using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class ForgotPasswordCommand(ForgotPasswordDto dto) : IRequest<BaseApiResponse<bool>>
{
    public ForgotPasswordDto Dto { get; set; } = dto;
}

public class ForgotPasswordCommandHandler(IAuthService Repository, ILogger<ForgotPasswordCommandHandler> Logger) : IRequestHandler<ForgotPasswordCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("ForgotPassword in process");
        var value = await Repository.SendOtp(request.Dto.Phone);
        return BaseApiResponse<bool>.Success(value, "If this number has an account, a code was sent to it");
    }
}
