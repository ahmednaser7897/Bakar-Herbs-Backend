using Application.DTOs.Expenses;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Expenses.Commands;

// Returns the new id
public class CreateExpenseCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateExpenseDto Dto { get; set; }
}

public class CreateExpenseCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateExpenseCommandHandler> Logger) : IRequestHandler<CreateExpenseCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Expense));
        await ExpenseRules.Check(UnitOfWork, request.Dto);
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Expense>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
