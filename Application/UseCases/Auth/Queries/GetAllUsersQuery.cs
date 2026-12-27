using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Queries;

public class GetAllUsersQuery : IRequest<BaseApiResponse<List<UserDto>>>;

public class GetAllUsersQueryHandler(IAuthService Repository, ILogger<GetAllUsersQueryHandler> Logger) : IRequestHandler<GetAllUsersQuery, BaseApiResponse<List<UserDto>>>
{
    public async Task<BaseApiResponse<List<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all users");
        return BaseApiResponse<List<UserDto>>.Success(await Repository.GetUsers());
    }
}
