using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Queries;

public class LoginQuery(LoginRequestDto dto) : IRequest<BaseApiResponse<LoginResponseDto>>
{
    public LoginRequestDto Dto { get; set; } = dto;
}

public class LoginQueryHandler(IAuthService Repository, ILogger<LoginQueryHandler> Logger) : IRequestHandler<LoginQuery, BaseApiResponse<LoginResponseDto>>
{
    public async Task<BaseApiResponse<LoginResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Login in process");
        var value = await Repository.Login(request.Dto);
        return BaseApiResponse<LoginResponseDto>.Success(value, "Logged in successfully");
    }
}
