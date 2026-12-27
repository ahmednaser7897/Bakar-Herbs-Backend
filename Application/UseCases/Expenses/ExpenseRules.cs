using Application.DTOs.Expenses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.Expenses;

public static class ExpenseRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateExpenseDto dto)
    {
        _ = await unitOfWork.GetRepository<ExpenseType>().GetById(dto.ExpenseTypeId) ?? throw new NotFoundException(nameof(ExpenseType), dto.ExpenseTypeId);
        if (dto.WorkerId is not int workerId)
        {
            if (dto.AdvanceDeducted > 0) throw new BadRequestException("Choose the worker to deduct the advance from");
            return;
        }
        _ = await unitOfWork.GetRepository<Worker>().GetById(workerId) ?? throw new NotFoundException(nameof(Worker), workerId);
        if (dto.AdvanceDeducted > dto.Amount) throw new BadRequestException("The deducted advance is more than the salary");
        if (dto.AdvanceDeducted == 0) return;
        var advances = await unitOfWork.GetRepository<WorkerAdvance>().Sum(x => x.WorkerId == workerId, x => x.Amount);
        var deducted = await unitOfWork.GetRepository<Expense>().Sum(x => x.WorkerId == workerId && x.Id != dto.Id, x => x.AdvanceDeducted);
        if (dto.AdvanceDeducted > advances - deducted) throw new BadRequestException("The deducted advance is more than what the worker still owes");
    }
}
