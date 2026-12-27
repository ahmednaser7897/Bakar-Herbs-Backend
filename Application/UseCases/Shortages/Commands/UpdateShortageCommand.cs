using Application.DTOs.Response;
using Application.DTOs.Shortages;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Commands;

public class UpdateShortageCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateShortageDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateShortageCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateShortageCommandHandler> Logger) : IRequestHandler<UpdateShortageCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateShortageCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Shortage), request.Id);
        var model = await UnitOfWork.GetRepository<Shortage>().GetById(request.Id) ?? throw new NotFoundException(nameof(Shortage), request.Id);
        request.Dto.Id = model.Id;
        await ShortageRules.Check(UnitOfWork, request.Dto);
        // Writes every column, so ToEntit() must set all of them
        var updated = request.Dto.ToEntit();
        updated.ResolvedByInvoiceId = model.ResolvedByInvoiceId;
        updated.ResolvedAt = model.ResolvedAt;
        await UnitOfWork.GetRepository<Shortage>().Update(updated);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
