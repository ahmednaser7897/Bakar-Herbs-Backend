using Application.DTOs.ExpenseTypes;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.ExpenseTypes;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ExpenseTypes.Queries;

public class GetExpenseTypeByIdQuery(int id) : IRequest<BaseApiResponse<ExpenseTypeDto>>
{
    public int Id { get; set; } = id;
}

public class GetExpenseTypeByIdQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetExpenseTypeByIdQueryHandler> Logger) : IRequestHandler<GetExpenseTypeByIdQuery, BaseApiResponse<ExpenseTypeDto>>
{
    public async Task<BaseApiResponse<ExpenseTypeDto>> Handle(GetExpenseTypeByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(ExpenseType), request.Id);
        var model = await UnitOfWork.GetRepository<ExpenseType>().GetByIdWithSpec(new GetExpenseTypeSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(ExpenseType), request.Id);
        return BaseApiResponse<ExpenseTypeDto>.Success(ExpenseTypeDto.FromEntit(model));
    }
}
