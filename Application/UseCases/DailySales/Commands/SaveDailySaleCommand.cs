using Application.DTOs.DailySales;
using Application.DTOs.Response;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.DailySales;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.DailySales.Commands;

// There is one row per day: saving a day that exists replaces its numbers
public class SaveDailySaleCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateDailySaleDto Dto { get; set; }
}

public class SaveDailySaleCommandHandler(IUnitOfWork UnitOfWork, ILogger<SaveDailySaleCommandHandler> Logger) : IRequestHandler<SaveDailySaleCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(SaveDailySaleCommand request, CancellationToken cancellationToken)
    {
        var date = request.Dto.SaleDate!.Value;
        Logger.LogInformation("Saving the sales of {Date}", date);
        if (date > ShopClock.Today) throw new BadRequestException("The date can't be in the future");
        var repository = UnitOfWork.GetRepository<DailySale>();
        var old = (await repository.GetAllWithSpec(new GetDailySaleByDateSpec(date))).FirstOrDefault();
        request.Dto.Id = old?.Id ?? 0;
        var model = request.Dto.ToEntit();
        if (old == null) await repository.Add(model);
        else await repository.Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<int>.Success(model.Id, "Saved successfully");
    }
}
