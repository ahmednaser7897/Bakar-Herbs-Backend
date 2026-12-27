using Application.DTOs.Response;
using Application.DTOs.Workers;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Workers.Commands;

// Returns the new id
public class CreateWorkerCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateWorkerDto Dto { get; set; }
}

public class CreateWorkerCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateWorkerCommandHandler> Logger) : IRequestHandler<CreateWorkerCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateWorkerCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Worker));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Worker>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
