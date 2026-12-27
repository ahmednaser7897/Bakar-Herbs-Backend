namespace Application.DTOs.Reports;

// Totals used inside other DTOs
public record InvoiceTotals(decimal Paid, decimal Returned, decimal Refunded);

public record SupplierTotals(decimal InvoicesTotal, decimal PaidTotal, decimal ReturnsTotal, decimal RefundsTotal)
{
    // What we still owe. Negative = the supplier owes us
    public decimal Remaining => InvoicesTotal - PaidTotal - (ReturnsTotal - RefundsTotal);
}

public record WorkerTotals(decimal AdvancesTotal, decimal DeductedTotal)
{
    public decimal Remaining => AdvancesTotal - DeductedTotal;
}

public class NamedAmountDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class SummaryDto
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public decimal SalesCash { get; set; }
    public decimal SalesWallet { get; set; }
    public decimal SalesInstapay { get; set; }
    public decimal Sales => SalesCash + SalesWallet + SalesInstapay;
    // Opening balances are old debt, so they aren't counted
    public decimal Purchases { get; set; }
    public decimal Returns { get; set; }
    public decimal Expenses { get; set; }
    // An estimate: some of what was bought isn't sold yet
    public decimal Profit => Sales - (Purchases - Returns) - Expenses;
    // Shown alone, they never change the profit
    public decimal Withdrawals { get; set; }
    public decimal Advances { get; set; }
    public decimal SupplierPayments { get; set; }
    public List<NamedAmountDto> ExpensesByType { get; set; } = [];
}

public class PeriodRowDto
{
    // The day, or the first day of the month
    public DateOnly Date { get; set; }
    public decimal Sales { get; set; }
    public decimal Purchases { get; set; }
    public decimal Returns { get; set; }
    public decimal Expenses { get; set; }
    public decimal Profit => Sales - (Purchases - Returns) - Expenses;
}

public class SupplierReportDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    // In the chosen period
    public decimal Purchases { get; set; }
    public decimal Returns { get; set; }
    public decimal Paid { get; set; }
    // Until today
    public decimal Remaining { get; set; }
}

public class WorkerReportDto
{
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    // In the chosen period
    public decimal Salaries { get; set; }
    public decimal Advances { get; set; }
    public decimal Deducted { get; set; }
    // Until today
    public decimal AdvancesRemaining { get; set; }
}

public class ExpiringItemDto
{
    // Id of the purchase invoice line
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    // Negative = already expired
    public int DaysLeft { get; set; }
    public decimal Quantity { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int PurchaseInvoiceId { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public string? SupplierName { get; set; }
}

public class HomeDto
{
    public DateOnly Today { get; set; }
    public string ShopName { get; set; } = string.Empty;
    // false = nobody wrote the sales of today yet
    public bool TodaySalesRecorded { get; set; }
    public SummaryDto TodaySummary { get; set; } = new();
    public SummaryDto MonthSummary { get; set; } = new();
    // The last 7 days, for the chart
    public List<PeriodRowDto> LastDays { get; set; } = [];
    public decimal SuppliersRemaining { get; set; }
    public int OpenShortages { get; set; }
    public int ExpiringItems { get; set; }
    public int PriceReviews { get; set; }
    public int RunningOffers { get; set; }
}
