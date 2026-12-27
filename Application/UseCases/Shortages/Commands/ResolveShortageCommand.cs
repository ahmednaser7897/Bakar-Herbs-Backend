using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Shortages.Commands;

// By hand: the shortage is over without a purchase invoice, or it is needed again
public class ResolveShortageCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
    public required bool Resolved { get; set; }
}

public class ResolveShortageCommandHandler(IUnitOfWork UnitOfWork, ILogger<ResolveShortageCommandHandler> Logger) : IRequestHandler<ResolveShortageCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(ResolveShortageCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Setting shortage {Id} resolved to {Resolved}", request.Id, request.Resolved);
        var model = await UnitOfWork.GetRepository<Shortage>().GetById(request.Id) ?? throw new NotFoundException(nameof(Shortage), request.Id);
        if (!request.Resolved && model.ProductId != null
            && await UnitOfWork.GetRepository<Shortage>().Any(x => x.ProductId == model.ProductId && x.ResolvedAt == null && x.Id != model.Id))
            throw new ConflictException("This product is already in the shortages");
        model.ResolvedAt = request.Resolved ? DateTimeOffset.UtcNow : null;
        model.ResolvedByInvoiceId = null;
        await UnitOfWork.GetRepository<Shortage>().Update(model);
        await UnitOfWork.Complete();
        return BaseApiResponse<bool>.Success(true, "Updated successfully");
    }
}
