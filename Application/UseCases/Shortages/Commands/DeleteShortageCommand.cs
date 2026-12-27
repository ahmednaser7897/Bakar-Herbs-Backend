using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Commands;

public class DeleteShortageCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteShortageCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteShortageCommandHandler> Logger) : IRequestHandler<DeleteShortageCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteShortageCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Shortage), request.Id);
        var model = await UnitOfWork.GetRepository<Shortage>().GetById(request.Id) ?? throw new NotFoundException(nameof(Shortage), request.Id);
        await UnitOfWork.GetRepository<Shortage>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
