using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.DailySales.Commands;

public class DeleteDailySaleCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteDailySaleCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteDailySaleCommandHandler> Logger) : IRequestHandler<DeleteDailySaleCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteDailySaleCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(DailySale), request.Id);
        var model = await UnitOfWork.GetRepository<DailySale>().GetById(request.Id) ?? throw new NotFoundException(nameof(DailySale), request.Id);
        await UnitOfWork.GetRepository<DailySale>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
