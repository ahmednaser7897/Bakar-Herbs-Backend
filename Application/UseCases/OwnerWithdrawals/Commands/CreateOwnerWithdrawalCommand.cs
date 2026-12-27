using Application.DTOs.OwnerWithdrawals;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.OwnerWithdrawals.Commands;

// Returns the new id
public class CreateOwnerWithdrawalCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateOwnerWithdrawalDto Dto { get; set; }
}

public class CreateOwnerWithdrawalCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateOwnerWithdrawalCommandHandler> Logger) : IRequestHandler<CreateOwnerWithdrawalCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateOwnerWithdrawalCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(OwnerWithdrawal));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<OwnerWithdrawal>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
