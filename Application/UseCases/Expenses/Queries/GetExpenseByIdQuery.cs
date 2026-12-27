using Application.DTOs.Expenses;
using Application.DTOs.Response;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Expenses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Expenses.Queries;

public class GetExpenseByIdQuery(int id) : IRequest<BaseApiResponse<ExpenseDto>>
{
    public int Id { get; set; } = id;
}

public class GetExpenseByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetExpenseByIdQueryHandler> Logger) : IRequestHandler<GetExpenseByIdQuery, BaseApiResponse<ExpenseDto>>
{
    public async Task<BaseApiResponse<ExpenseDto>> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Expense), request.Id);
        var model = await UnitOfWork.GetRepository<Expense>().GetByIdWithSpec(new GetExpenseSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Expense), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<ExpenseDto>.Success(ExpenseDto.FromEntit(model, names));
    }
}
