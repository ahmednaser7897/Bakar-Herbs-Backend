using Application.DTOs.Accounts;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

// Everyone is an admin for now. Another role is chosen here later
public class CreateUserCommand(CreateUserDto dto) : IRequest<BaseApiResponse<string>>
{
    public CreateUserDto Dto { get; set; } = dto;
}

public class CreateUserCommandHandler(IAuthService Repository, ILogger<CreateUserCommandHandler> Logger) : IRequestHandler<CreateUserCommand, BaseApiResponse<string>>
{
    public async Task<BaseApiResponse<string>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("CreateUser in process");
        var value = await Repository.CreateUser(request.Dto, UserRoles.Admin);
        return BaseApiResponse<string>.Success(value, "Saved successfully");
    }
}
