using Domain.AppConstants;
using Domain.Specification.Params;

namespace Application.DTOs.Response;

public class PagedResponse(
    int pageIndex,
    int pageSize,
    int totalCount)
{
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
    public int TotalCount { get; set; } = totalCount;
    public bool HasNextPage => PageIndex < TotalPages;
    public bool HasPreviousPage => PageIndex > 1;
    public static PagedResponse From(PaginationParams param, int totalCount) => new(
        pageIndex: param.PageIndex ?? MyAppConstants.InitPaginationPageIndex,
        pageSize: param.PageSize > 0 ? param.PageSize.Value : MyAppConstants.PaginationPageSize,
        totalCount: totalCount);
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
