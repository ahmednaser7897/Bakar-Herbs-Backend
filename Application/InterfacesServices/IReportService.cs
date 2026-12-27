using Application.DTOs.Reports;

namespace Application.InterfacesServices;

// Totals calculated by SQL. Nothing here is stored, so two screens can never show different numbers
public interface IReportService
{
    Task<Dictionary<int, InvoiceTotals>> GetInvoiceTotals(List<int> invoiceIds);
    Task<Dictionary<int, SupplierTotals>> GetSupplierTotals(List<int> supplierIds);
    Task<Dictionary<int, WorkerTotals>> GetWorkerTotals(List<int> workerIds);
    Task<SummaryDto> GetSummary(DateOnly from, DateOnly to);
    Task<List<PeriodRowDto>> GetPeriods(DateOnly from, DateOnly to, bool byMonth);
    Task<List<SupplierReportDto>> GetSuppliers(DateOnly from, DateOnly to);
    Task<List<WorkerReportDto>> GetWorkers(DateOnly from, DateOnly to);
    Task<List<ExpiringItemDto>> GetExpiring();
    Task<HomeDto> GetHome();
}
