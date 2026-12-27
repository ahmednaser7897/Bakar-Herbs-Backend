using Domain.Abstraction;

namespace Domain.Entities;

// Not an expense by itself: it is counted when the salary is paid
public class WorkerAdvance : IEntity
{
    // WorkerAdvance must have a Worker
    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly AdvanceDate { get; set; }
    public string? Notes { get; set; }
}
