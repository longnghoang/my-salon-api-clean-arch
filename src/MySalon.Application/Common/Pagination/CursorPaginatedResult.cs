namespace MySalon.Application.Common.Pagination;

public sealed record CursorPaginatedResult<T>(
    IReadOnlyList<T> Items,
    CursorPaginationInfo Paging);

public sealed record CursorPaginationInfo(
    string? Before,
    string? After,
    bool HasNext,
    bool HasPrevious);
