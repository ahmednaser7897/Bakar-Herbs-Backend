using Application.DTOs.Response;
using Application.DTOs.Shortages;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Commands;

// Returns the new id
public class CreateShortageCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateShortageDto Dto { get; set; }
}

public class CreateShortageCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateShortageCommandHandler> Logger) : IRequestHandler<CreateShortageCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateShortageCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Shortage));
        await ShortageRules.Check(UnitOfWork, request.Dto);
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Shortage>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
