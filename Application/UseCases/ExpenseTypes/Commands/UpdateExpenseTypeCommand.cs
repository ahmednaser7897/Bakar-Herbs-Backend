using Application.DTOs.ExpenseTypes;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.ExpenseTypes.Commands;

public class UpdateExpenseTypeCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateExpenseTypeDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateExpenseTypeCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateExpenseTypeCommandHandler> Logger) : IRequestHandler<UpdateExpenseTypeCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateExpenseTypeCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(ExpenseType), request.Id);
        var model = await UnitOfWork.GetRepository<ExpenseType>().GetById(request.Id) ?? throw new NotFoundException(nameof(ExpenseType), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<ExpenseType>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
