using Application.DTOs.Reports;
using Application.InterfacesServices;
using Application.Services;
using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using static Application.Resources.LocalizableHelber;

namespace Infrastructure.Services;

// It uses the DbContext directly because GROUP BY can't be written as a specification.
// Deleted rows are already excluded by the query filters.
public class ReportService(AppDbContext context) : IReportService
{
    private readonly AppDbContext _context = context;

    public async Task<Dictionary<int, InvoiceTotals>> GetInvoiceTotals(List<int> invoiceIds)
    {
        var paid = await _context.SupplierPayments.Where(x => x.PurchaseInvoiceId != null && invoiceIds.Contains(x.PurchaseInvoiceId.Value))
            .GroupBy(x => x.PurchaseInvoiceId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var returns = await _context.PurchaseReturns.Where(x => x.PurchaseInvoiceId != null && invoiceIds.Contains(x.PurchaseInvoiceId.Value))
            .GroupBy(x => x.PurchaseInvoiceId!.Value).Select(g => new { g.Key, Total = g.Sum(x => x.Total), Refund = g.Sum(x => x.RefundAmount) }).ToDictionaryAsync(x => x.Key);
        return invoiceIds.Distinct().ToDictionary(id => id, id => new InvoiceTotals(
            paid.GetValueOrDefault(id), returns.GetValueOrDefault(id)?.Total ?? 0, returns.GetValueOrDefault(id)?.Refund ?? 0));
    }

    public async Task<Dictionary<int, SupplierTotals>> GetSupplierTotals(List<int> supplierIds)
    {
        var invoices = await _context.PurchaseInvoices.Where(x => x.SupplierId != null && supplierIds.Contains(x.SupplierId.Value))
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Total) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var paid = await _context.SupplierPayments.Where(x => x.SupplierId != null && supplierIds.Contains(x.SupplierId.Value))
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var returns = await _context.PurchaseReturns.Where(x => x.SupplierId != null && supplierIds.Contains(x.SupplierId.Value))
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Total = g.Sum(x => x.Total), Refund = g.Sum(x => x.RefundAmount) }).ToDictionaryAsync(x => x.Key);
        return supplierIds.Distinct().ToDictionary(id => id, id => new SupplierTotals(
            invoices.GetValueOrDefault(id), paid.GetValueOrDefault(id), returns.GetValueOrDefault(id)?.Total ?? 0, returns.GetValueOrDefault(id)?.Refund ?? 0));
    }

    public async Task<Dictionary<int, WorkerTotals>> GetWorkerTotals(List<int> workerIds)
    {
        var advances = await _context.WorkerAdvances.Where(x => workerIds.Contains(x.WorkerId))
            .GroupBy(x => x.WorkerId).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var deducted = await _context.Expenses.Where(x => x.WorkerId != null && workerIds.Contains(x.WorkerId.Value))
            .GroupBy(x => x.WorkerId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.AdvanceDeducted) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        return workerIds.Distinct().ToDictionary(id => id, id => new WorkerTotals(advances.GetValueOrDefault(id), deducted.GetValueOrDefault(id)));
    }

    public async Task<SummaryDto> GetSummary(DateOnly from, DateOnly to)
    {
        var sales = _context.DailySales.Where(x => x.SaleDate >= from && x.SaleDate <= to);
        var expenses = _context.Expenses.Where(x => x.ExpenseDate >= from && x.ExpenseDate <= to);
        var byType = await expenses.GroupBy(x => new { x.ExpenseTypeId, x.ExpenseType.NameEn, x.ExpenseType.NameAr })
            .Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToListAsync();
        return new SummaryDto
        {
            From = from,
            To = to,
            SalesCash = await sales.SumAsync(x => x.CashAmount),
            SalesWallet = await sales.SumAsync(x => x.WalletAmount),
            SalesInstapay = await sales.SumAsync(x => x.InstapayAmount),
            Purchases = await _context.PurchaseInvoices.Where(x => !x.IsOpeningBalance && x.InvoiceDate >= from && x.InvoiceDate <= to).SumAsync(x => x.Total),
            Returns = await _context.PurchaseReturns.Where(x => x.ReturnDate >= from && x.ReturnDate <= to).SumAsync(x => x.Total),
            Expenses = byType.Sum(x => x.Amount),
            Withdrawals = await _context.OwnerWithdrawals.Where(x => x.WithdrawalDate >= from && x.WithdrawalDate <= to).SumAsync(x => x.Amount),
            Advances = await _context.WorkerAdvances.Where(x => x.AdvanceDate >= from && x.AdvanceDate <= to).SumAsync(x => x.Amount),
            SupplierPayments = await _context.SupplierPayments.Where(x => x.PaidAt >= from && x.PaidAt <= to).SumAsync(x => x.Amount),
            ExpensesByType = [.. byType.OrderByDescending(x => x.Amount).Select(x => new NamedAmountDto { Id = x.Key.ExpenseTypeId, Name = GetLocalized(x.Key.NameEn, x.Key.NameAr), Amount = x.Amount })],
        };
    }

    public async Task<List<PeriodRowDto>> GetPeriods(DateOnly from, DateOnly to, bool byMonth)
    {
        var sales = await _context.DailySales.Where(x => x.SaleDate >= from && x.SaleDate <= to)
            .Select(x => new { Date = x.SaleDate, Amount = x.CashAmount + x.WalletAmount + x.InstapayAmount }).ToListAsync();
        var purchases = await _context.PurchaseInvoices.Where(x => !x.IsOpeningBalance && x.InvoiceDate >= from && x.InvoiceDate <= to)
            .GroupBy(x => x.InvoiceDate).Select(g => new { Date = g.Key, Amount = g.Sum(x => x.Total) }).ToListAsync();
        var returns = await _context.PurchaseReturns.Where(x => x.ReturnDate >= from && x.ReturnDate <= to)
            .GroupBy(x => x.ReturnDate).Select(g => new { Date = g.Key, Amount = g.Sum(x => x.Total) }).ToListAsync();
        var expenses = await _context.Expenses.Where(x => x.ExpenseDate >= from && x.ExpenseDate <= to)
            .GroupBy(x => x.ExpenseDate).Select(g => new { Date = g.Key, Amount = g.Sum(x => x.Amount) }).ToListAsync();

        // One row for each period, also when nothing happened in it
        var rows = new SortedDictionary<DateOnly, PeriodRowDto>();
        DateOnly Key(DateOnly date) => byMonth ? new DateOnly(date.Year, date.Month, 1) : date;
        for (var date = Key(from); date <= to; date = byMonth ? date.AddMonths(1) : date.AddDays(1)) rows[date] = new PeriodRowDto { Date = date };
        foreach (var x in sales) rows[Key(x.Date)].Sales += x.Amount;
        foreach (var x in purchases) rows[Key(x.Date)].Purchases += x.Amount;
        foreach (var x in returns) rows[Key(x.Date)].Returns += x.Amount;
        foreach (var x in expenses) rows[Key(x.Date)].Expenses += x.Amount;
        return [.. rows.Values];
    }

    public async Task<List<SupplierReportDto>> GetSuppliers(DateOnly from, DateOnly to)
    {
        var suppliers = await _context.Suppliers.AsNoTracking().Select(x => new { x.Id, x.Name }).ToListAsync();
        var totals = await GetSupplierTotals([.. suppliers.Select(x => x.Id)]);
        var purchases = await _context.PurchaseInvoices.Where(x => x.SupplierId != null && !x.IsOpeningBalance && x.InvoiceDate >= from && x.InvoiceDate <= to)
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Total) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var returns = await _context.PurchaseReturns.Where(x => x.SupplierId != null && x.ReturnDate >= from && x.ReturnDate <= to)
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Total) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        var paid = await _context.SupplierPayments.Where(x => x.SupplierId != null && x.PaidAt >= from && x.PaidAt <= to)
            .GroupBy(x => x.SupplierId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        return [.. suppliers.Select(x => new SupplierReportDto
        {
            SupplierId = x.Id,
            SupplierName = x.Name,
            Purchases = purchases.GetValueOrDefault(x.Id),
            Returns = returns.GetValueOrDefault(x.Id),
            Paid = paid.GetValueOrDefault(x.Id),
            Remaining = totals[x.Id].Remaining,
        }).Where(x => x.Purchases != 0 || x.Returns != 0 || x.Paid != 0 || x.Remaining != 0).OrderByDescending(x => x.Remaining).ThenByDescending(x => x.Purchases)];
    }

    public async Task<List<WorkerReportDto>> GetWorkers(DateOnly from, DateOnly to)
    {
        var workers = await _context.Workers.AsNoTracking().Select(x => new { x.Id, x.Name }).ToListAsync();
        var totals = await GetWorkerTotals([.. workers.Select(x => x.Id)]);
        var salaries = await _context.Expenses.Where(x => x.WorkerId != null && x.ExpenseDate >= from && x.ExpenseDate <= to)
            .GroupBy(x => x.WorkerId!.Value).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount), Deducted = g.Sum(x => x.AdvanceDeducted) }).ToDictionaryAsync(x => x.Key);
        var advances = await _context.WorkerAdvances.Where(x => x.AdvanceDate >= from && x.AdvanceDate <= to)
            .GroupBy(x => x.WorkerId).Select(g => new { g.Key, Amount = g.Sum(x => x.Amount) }).ToDictionaryAsync(x => x.Key, x => x.Amount);
        return [.. workers.Select(x => new WorkerReportDto
        {
            WorkerId = x.Id,
            WorkerName = x.Name,
            Salaries = salaries.GetValueOrDefault(x.Id)?.Amount ?? 0,
            Deducted = salaries.GetValueOrDefault(x.Id)?.Deducted ?? 0,
            Advances = advances.GetValueOrDefault(x.Id),
            AdvancesRemaining = totals[x.Id].Remaining,
        }).OrderByDescending(x => x.AdvancesRemaining).ThenBy(x => x.WorkerName)];
    }

    public async Task<List<ExpiringItemDto>> GetExpiring()
    {
        var today = ShopClock.Today;
        var items = await (await ExpiringQuery(today)).AsNoTracking()
            .Include(x => x.Product).Include(x => x.PurchaseInvoice.Supplier).OrderBy(x => x.ExpiryDate).ToListAsync();
        return [.. items.Select(x => new ExpiringItemDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = GetLocalized(x.Product.NameEn, x.Product.NameAr),
            ExpiryDate = x.ExpiryDate!.Value,
            DaysLeft = x.ExpiryDate.Value.DayNumber - today.DayNumber,
            Quantity = x.Quantity,
            UnitName = x.UnitName,
            PurchaseInvoiceId = x.PurchaseInvoiceId,
            PurchaseDate = x.PurchaseInvoice.InvoiceDate,
            SupplierName = x.PurchaseInvoice.Supplier?.Name,
        })];
    }

    public async Task<HomeDto> GetHome()
    {
        var today = ShopClock.Today;
        var supplierIds = await _context.Suppliers.Select(x => x.Id).ToListAsync();
        return new HomeDto
        {
            Today = today,
            ShopName = await _context.ShopSettings.Select(x => x.ShopName).FirstAsync(),
            TodaySalesRecorded = await _context.DailySales.AnyAsync(x => x.SaleDate == today),
            TodaySummary = await GetSummary(today, today),
            MonthSummary = await GetSummary(new DateOnly(today.Year, today.Month, 1), today),
            LastDays = await GetPeriods(today.AddDays(-6), today, byMonth: false),
            SuppliersRemaining = (await GetSupplierTotals(supplierIds)).Values.Sum(x => x.Remaining),
            OpenShortages = await _context.Shortages.CountAsync(x => x.ResolvedAt == null),
            ExpiringItems = await (await ExpiringQuery(today)).CountAsync(),
            PriceReviews = await _context.Products.CountAsync(x => x.PriceReviewNeeded && x.IsActive),
            RunningOffers = await _context.Offers.CountAsync(x => x.IsActive && x.StartsAt <= today && x.EndsAt >= today),
        };
    }

    private async Task<IQueryable<PurchaseInvoiceItem>> ExpiringQuery(DateOnly today)
    {
        var limit = today.AddDays(await _context.ShopSettings.Select(x => x.ExpiryAlertDays).FirstAsync());
        return _context.PurchaseInvoiceItems.Where(x => x.ExpiryDate != null && x.ExpiryDate <= limit && !x.ExpiryHandled);
    }
}
