using Domain.Enums;

namespace Domain.Specification.Params;

// Lists that are filtered by a period. Both days are included.
public class DateRangeParams : PaginationParams
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}

public class ProductParams : PaginationParams
{
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public int? SupplierId { get; set; }
    public bool? IsActive { get; set; }
    public bool? PriceReviewNeeded { get; set; }
}

public class PurchaseParams : DateRangeParams
{
    public int? SupplierId { get; set; }
    public int? PurchaseInvoiceId { get; set; }
}

public class ExpenseParams : DateRangeParams
{
    public int? ExpenseTypeId { get; set; }
    public int? WorkerId { get; set; }
}

public class ShortageParams : PaginationParams
{
    public ShortageType? Type { get; set; }
    public bool Resolved { get; set; } = false;
}

public class OfferParams : PaginationParams
{
    // true = running today only
    public bool? OnlyRunning { get; set; }
    public DateOnly Today { get; internal set; }
    public OfferParams At(DateOnly today) { Today = today; return this; }
}

public class ActiveParams : PaginationParams
{
    public bool? IsActive { get; set; }
}
