using System.Text;

namespace MySalon.Application.Common.Pagination;

public static class CursorHelper
{
    public static string Encode(long id)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(id.ToString()));
    }

    public static long? Decode(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return null;
        }

        try
        {
            var bytes = Convert.FromBase64String(cursor);
            var decoded = Encoding.UTF8.GetString(bytes);
            if (long.TryParse(decoded, out var id) && id > 0)
            {
                return id;
            }
        }
        catch (FormatException)
        {
            // Return null on invalid Base64 cursor format
        }

        return null;
    }

    public static bool IsValidCursor(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return true;
        }

        return Decode(cursor).HasValue;
    }
}
