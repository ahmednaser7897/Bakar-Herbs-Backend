using Application.DTOs.ExpenseTypes;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.ExpenseTypes;
using Domain.Specification.Params;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ExpenseTypes.Queries;

public class GetAllExpenseTypesQuery(PaginationParams param) : IRequest<BaseApiResponse<List<ExpenseTypeDto>>>
{
    public PaginationParams Param { get; set; } = param;
}

public class GetAllExpenseTypesQueryHandler(IUnitOfWork UnitOfWork, ILogger<GetAllExpenseTypesQueryHandler> Logger) : IRequestHandler<GetAllExpenseTypesQuery, BaseApiResponse<List<ExpenseTypeDto>>>
{
    public async Task<BaseApiResponse<List<ExpenseTypeDto>>> Handle(GetAllExpenseTypesQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting all {Entity} with pagination", nameof(ExpenseType));
        var spec = new GetExpenseTypeSpec(request.Param);
        var models = await UnitOfWork.GetRepository<ExpenseType>().GetAllWithSpec(spec);
        // The count uses the same filter; pagination stays null when the client doesn't send PageIndex
        var pagination = request.Param.PageIndex > 0
            ? PagedResponse.From(request.Param, await UnitOfWork.GetRepository<ExpenseType>().CountWithSpec(spec)) : null;
        return BaseApiResponse<List<ExpenseTypeDto>>.Success(data: [.. models.Select(x => ExpenseTypeDto.FromEntit(x))], pagination: pagination);
    }
}
