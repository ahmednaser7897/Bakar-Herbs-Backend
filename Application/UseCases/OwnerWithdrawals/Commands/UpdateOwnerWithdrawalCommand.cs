using Application.DTOs.OwnerWithdrawals;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.OwnerWithdrawals.Commands;

public class UpdateOwnerWithdrawalCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateOwnerWithdrawalDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateOwnerWithdrawalCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateOwnerWithdrawalCommandHandler> Logger) : IRequestHandler<UpdateOwnerWithdrawalCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateOwnerWithdrawalCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(OwnerWithdrawal), request.Id);
        var model = await UnitOfWork.GetRepository<OwnerWithdrawal>().GetById(request.Id) ?? throw new NotFoundException(nameof(OwnerWithdrawal), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<OwnerWithdrawal>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
