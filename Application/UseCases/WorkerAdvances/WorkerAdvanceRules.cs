using Application.DTOs.WorkerAdvances;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;

namespace Application.UseCases.WorkerAdvances;

// Checks shared by create, update and delete
public static class WorkerAdvanceRules
{
    public static async Task Check(IUnitOfWork unitOfWork, CreateWorkerAdvanceDto dto)
    {
        _ = await unitOfWork.GetRepository<Worker>().GetById(dto.WorkerId) ?? throw new NotFoundException(nameof(Worker), dto.WorkerId);
        if (dto.Id == 0) return;
        var old = await unitOfWork.GetRepository<WorkerAdvance>().GetById(dto.Id);
        await CheckBalance(unitOfWork, old!.WorkerId, exceptAdvanceId: dto.Id, newAmount: old.WorkerId == dto.WorkerId ? dto.Amount : 0);
    }

    // What was already taken from the salary can't become more than the advances
    public static async Task CheckBalance(IUnitOfWork unitOfWork, int workerId, int exceptAdvanceId, decimal newAmount = 0)
    {
        var advances = await unitOfWork.GetRepository<WorkerAdvance>().Sum(x => x.WorkerId == workerId && x.Id != exceptAdvanceId, x => x.Amount);
        var deducted = await unitOfWork.GetRepository<Expense>().Sum(x => x.WorkerId == workerId, x => x.AdvanceDeducted);
        if (advances + newAmount < deducted)
            throw new BadRequestException("This advance was already deducted from a salary");
    }
}
