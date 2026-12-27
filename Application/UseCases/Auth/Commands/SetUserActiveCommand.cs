using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth.Commands;

public class SetUserActiveCommand(string userId, bool isActive, string currentUserId) : IRequest<BaseApiResponse<bool>>
{
    public string UserId { get; set; } = userId;
    public bool IsActive { get; set; } = isActive;
    public string CurrentUserId { get; set; } = currentUserId;
}

public class SetUserActiveCommandHandler(IAuthService Repository, ILogger<SetUserActiveCommandHandler> Logger) : IRequestHandler<SetUserActiveCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(SetUserActiveCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("SetUserActive in process");
        var value = await Repository.SetActive(request.UserId, request.IsActive, request.CurrentUserId);
        return BaseApiResponse<bool>.Success(value, "Updated successfully");
    }
}
