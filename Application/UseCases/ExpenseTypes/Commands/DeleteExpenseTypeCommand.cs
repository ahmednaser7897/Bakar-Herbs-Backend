using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ExpenseTypes.Commands;

public class DeleteExpenseTypeCommand : IRequest<BaseApiResponse<bool>>
{
    public required int Id { get; set; }
}

public class DeleteExpenseTypeCommandHandler(IUnitOfWork UnitOfWork, ILogger<DeleteExpenseTypeCommandHandler> Logger) : IRequestHandler<DeleteExpenseTypeCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(DeleteExpenseTypeCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting {Entity} with Id {Id}", nameof(ExpenseType), request.Id);
        var model = await UnitOfWork.GetRepository<ExpenseType>().GetById(request.Id) ?? throw new NotFoundException(nameof(ExpenseType), request.Id);
        if (await UnitOfWork.GetRepository<Expense>().Any(x => x.ExpenseTypeId == model.Id))
            throw new BadRequestException("It is used in other records, so it can't be deleted");
        await UnitOfWork.GetRepository<ExpenseType>().Remove(model.Id);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Deleted successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
