using Application.DTOs.Response;
using Application.DTOs.UserAddresses;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.UserAddresses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.UserAddresses.Queries;

public class GetUserAddressesQuery(string userId) : IRequest<BaseApiResponse<List<UserAddressDto>>>
{
    public string UserId { get; set; } = userId;
}

public class GetUserAddressesQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetUserAddressesQueryHandler> Logger) : IRequestHandler<GetUserAddressesQuery, BaseApiResponse<List<UserAddressDto>>>
{
    public async Task<BaseApiResponse<List<UserAddressDto>>> Handle(GetUserAddressesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting the addresses of a user");
        var models = await UnitOfWork.GetRepository<UserAddress>().GetAllWithSpec(new GetUserAddressSpec(request.UserId));
        return BaseApiResponse<List<UserAddressDto>>.Success([.. models.Select(UserAddressDto.FromEntit)]);
    }
}
