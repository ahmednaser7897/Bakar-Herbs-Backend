using Application.DTOs.Expenses;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Expenses.Commands;

public class UpdateExpenseCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateExpenseDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateExpenseCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateExpenseCommandHandler> Logger) : IRequestHandler<UpdateExpenseCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Expense), request.Id);
        var model = await UnitOfWork.GetRepository<Expense>().GetById(request.Id) ?? throw new NotFoundException(nameof(Expense), request.Id);
        request.Dto.Id = model.Id;
        await ExpenseRules.Check(UnitOfWork, request.Dto);
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Expense>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
