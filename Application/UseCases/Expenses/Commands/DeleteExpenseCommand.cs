using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Expenses.Commands;

public class DeleteExpenseCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteExpenseCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteExpenseCommandHandler> Logger) : IRequestHandler<DeleteExpenseCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(Expense), request.Id);
        var model = await UnitOfWork.GetRepository<Expense>().GetById(request.Id) ?? throw new NotFoundException(nameof(Expense), request.Id);
        await UnitOfWork.GetRepository<Expense>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
