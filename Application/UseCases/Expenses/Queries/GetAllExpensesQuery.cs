using Application.DTOs.Expenses;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Expenses;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Expenses.Queries;

public class GetAllExpensesQuery(ExpenseParams param) : IRequest<BaseApiResponse<List<ExpenseDto>>>
{
    public ExpenseParams Param { get; set; } = param;
}

public class GetAllExpensesQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetAllExpensesQueryHandler> Logger) : IRequestHandler<GetAllExpensesQuery, BaseApiResponse<List<ExpenseDto>>>
{
    public async Task<BaseApiResponse<List<ExpenseDto>>> Handle(GetAllExpensesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(Expense));
        var spec = new GetExpenseSpec(request.Param);
        var models = await UnitOfWork.GetRepository<Expense>().GetAllWithSpec(spec);
        var names = await AuthService.GetUserNames();
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<Expense>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<ExpenseDto>>.Success(data: [.. models.Select(x => ExpenseDto.FromEntit(x, names))], pagination: pagination);
    }
}
