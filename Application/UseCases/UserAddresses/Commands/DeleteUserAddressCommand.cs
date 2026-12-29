using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.UserAddresses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.UserAddresses.Commands;

public class DeleteUserAddressCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
    public required string UserId { get; set; }
}

public class DeleteUserAddressCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteUserAddressCommandHandler> Logger) : IRequestHandler<DeleteUserAddressCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteUserAddressCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(UserAddress), request.Id);
        var model = await UserAddressRules.GetOwn(UnitOfWork, request.Id, request.UserId);
        var repository = UnitOfWork.GetRepository<UserAddress>();
        if (model.IsDefault)
        {
            // The newest one left takes its place
            var next = (await repository.GetAllWithSpec(new GetUserAddressSpec(request.UserId))).FirstOrDefault(x => x.Id != model.Id);
            if (next != null)
            {
                next.IsDefault = true;
                await repository.Update(next);
            }
        }
        await repository.Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
