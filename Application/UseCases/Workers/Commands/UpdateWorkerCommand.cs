using Application.DTOs.Response;
using Application.DTOs.Workers;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Workers.Commands;

public class UpdateWorkerCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateWorkerDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateWorkerCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateWorkerCommandHandler> Logger) : IRequestHandler<UpdateWorkerCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateWorkerCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Worker), request.Id);
        var model = await UnitOfWork.GetRepository<Worker>().GetById(request.Id) ?? throw new NotFoundException(nameof(Worker), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Worker>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
