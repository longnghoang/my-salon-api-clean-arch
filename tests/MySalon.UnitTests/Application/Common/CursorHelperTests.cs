using MySalon.Application.Common.Pagination;

namespace MySalon.UnitTests.Application.Common;

public sealed class CursorHelperTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(1234567890123L)]
    public void EncodeAndDecode_RoundTripsPositiveIds(long id)
    {
        var cursor = CursorHelper.Encode(id);

        Assert.Equal(id, CursorHelper.Decode(cursor));
        Assert.True(CursorHelper.IsValidCursor(cursor));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Decode_EmptyCursor_ReturnsNullAndIsValid(string? cursor)
    {
        Assert.Null(CursorHelper.Decode(cursor));
        Assert.True(CursorHelper.IsValidCursor(cursor));
    }

    [Theory]
    [InlineData("not-base64!")]
    [InlineData("YWJj")] // "abc"
    [InlineData("MA==")] // "0"
    [InlineData("LTE=")] // "-1"
    public void Decode_InvalidCursor_ReturnsNullAndIsInvalid(string cursor)
    {
        Assert.Null(CursorHelper.Decode(cursor));
        Assert.False(CursorHelper.IsValidCursor(cursor));
    }
}
