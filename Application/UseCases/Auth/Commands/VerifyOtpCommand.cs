using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class VerifyOtpCommand(VerifyOtpDto dto) : IRequest<BaseApiResponse<bool>>
{
    public VerifyOtpDto Dto { get; set; } = dto;
}

public class VerifyOtpCommandHandler(IAuthService Repository, ILogger<VerifyOtpCommandHandler> Logger) : IRequestHandler<VerifyOtpCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("VerifyOtp in process");
        var value = await Repository.VerifyOtp(request.Dto.Phone, request.Dto.Code);
        return BaseApiResponse<bool>.Success(value, "Success");
    }
}
