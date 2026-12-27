using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Application.Common;
using MySalon.Application.Common.Pagination;

namespace MySalon.Application.Customers.Queries.GetCursorPagingCustomers;

public sealed class GetCursorPagingCustomersHandler(ICustomerRepository customerRepository)
    : IQueryHandler<GetCursorPagingCustomersQuery, Result<CursorPaginatedResult<CustomerDto>>>
{
    private const int MinPageSize = 1;
    private const int MaxPageSize = 100;
    private const int MaxSearchTextLength = 100;

    public async Task<Result<CursorPaginatedResult<CustomerDto>>> HandleAsync(
        GetCursorPagingCustomersQuery query,
        CancellationToken cancellationToken = default)
    {
        var validationError = Validate(query);
        if (validationError is not null)
        {
            return Result<CursorPaginatedResult<CustomerDto>>.Failure(validationError);
        }

        var beforeId = CursorHelper.Decode(query.Before);
        var afterId = CursorHelper.Decode(query.After);

        var (items, hasNext, hasPrevious) = await customerRepository.GetCursorPagingCustomersAsync(
            query.SearchText,
            query.PageSize,
            beforeId,
            afterId,
            cancellationToken);

        var mappedItems = items.Select(CustomerDto.FromEntity).ToList();

        var beforeCursor = mappedItems.Count > 0 ? CursorHelper.Encode(mappedItems[0].Id) : null;
        var afterCursor = mappedItems.Count > 0 ? CursorHelper.Encode(mappedItems[^1].Id) : null;

        var result = new CursorPaginatedResult<CustomerDto>(
            mappedItems,
            new CursorPaginationInfo(beforeCursor, afterCursor, hasNext, hasPrevious));

        return Result<CursorPaginatedResult<CustomerDto>>.Success(result);
    }

    private static Error? Validate(GetCursorPagingCustomersQuery query)
    {
        if (query.PageSize is < MinPageSize or > MaxPageSize)
        {
            return Error.Validation(
                "CursorPaging.InvalidPageSize",
                $"PageSize must be between {MinPageSize} and {MaxPageSize}.");
        }

        if (!string.IsNullOrEmpty(query.SearchText) && query.SearchText.Length > MaxSearchTextLength)
        {
            return Error.Validation(
                "CursorPaging.SearchTextTooLong",
                $"SearchText must not exceed {MaxSearchTextLength} characters.");
        }

        if (!string.IsNullOrEmpty(query.Before) && !string.IsNullOrEmpty(query.After))
        {
            return Error.Validation(
                "CursorPaging.ConflictingCursors",
                "Cannot provide both 'before' and 'after' cursors.");
        }

        if (!string.IsNullOrEmpty(query.Before) && !CursorHelper.IsValidCursor(query.Before))
        {
            return Error.Validation(
                "CursorPaging.InvalidBeforeCursor",
                "Invalid 'before' cursor format.");
        }

        if (!string.IsNullOrEmpty(query.After) && !CursorHelper.IsValidCursor(query.After))
        {
            return Error.Validation(
                "CursorPaging.InvalidAfterCursor",
                "Invalid 'after' cursor format.");
        }

        return null;
    }
}
