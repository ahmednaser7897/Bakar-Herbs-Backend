using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Queries;

public class GetUserQuery(string userId) : IRequest<BaseApiResponse<UserDto>>
{
    public string UserId { get; set; } = userId;
}

public class GetUserQueryHandler(IAuthService Repository, ILogger<GetUserQueryHandler> Logger) : IRequestHandler<GetUserQuery, BaseApiResponse<UserDto>>
{
    public async Task<BaseApiResponse<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("GetUser in process");
        var value = await Repository.GetUser(request.UserId);
        return BaseApiResponse<UserDto>.Success(value, "Success");
    }
}
