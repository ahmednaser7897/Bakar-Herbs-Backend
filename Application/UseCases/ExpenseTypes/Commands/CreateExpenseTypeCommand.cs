using Application.DTOs.ExpenseTypes;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ExpenseTypes.Commands;

// Returns the new id
public class CreateExpenseTypeCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateExpenseTypeDto Dto { get; set; }
}

public class CreateExpenseTypeCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateExpenseTypeCommandHandler> Logger) : IRequestHandler<CreateExpenseTypeCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateExpenseTypeCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(ExpenseType));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<ExpenseType>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
