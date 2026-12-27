using Domain.Exceptions;

namespace Application.Services;

// Without dates a report covers this month until today
public record ReportPeriod(DateOnly From, DateOnly To)
{
    public static ReportPeriod Create(DateOnly? from, DateOnly? to)
    {
        var end = to ?? ShopClock.Today;
        var start = from ?? new DateOnly(end.Year, end.Month, 1);
        if (start > end) throw new BadRequestException("The end date is before the start date");
        if (end.DayNumber - start.DayNumber > 366 * 5) throw new BadRequestException("The period is too long");
        return new ReportPeriod(start, end);
    }
}
