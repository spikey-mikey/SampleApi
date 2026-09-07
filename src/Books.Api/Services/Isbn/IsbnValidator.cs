#nullable enable
namespace Books.Api.Services.Isbn;

/// <summary>
/// Validates ISBN-10 and ISBN-13 identifiers, including their check digits.
/// Hyphens and spaces are ignored, so "978-0-306-40615-7" and "9780306406157" are
/// treated the same.
/// </summary>
public static class IsbnValidator
{
    /// <summary>
    /// Returns true when <paramref name="isbn"/> is a well-formed ISBN-10 or ISBN-13
    /// with a correct check digit. Null, empty and whitespace-only input is invalid.
    /// </summary>
    public static bool IsValid(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return false;
        }

        var normalized = Normalize(isbn);

        return normalized.Length switch
        {
            10 => IsValidIsbn10(normalized),
            13 => IsValidIsbn13(normalized),
            _ => false,
        };
    }

    /// <summary>
    /// Strips separators and upper-cases the ISBN-10 check character, without validating.
    /// </summary>
    public static string Normalize(string isbn)
    {
        var chars = isbn.Where(c => c != '-' && c != ' ').ToArray();
        return new string(chars).ToUpperInvariant();
    }

    private static bool IsValidIsbn10(string isbn)
    {
        var sum = 0;

        for (var i = 0; i < 9; i++)
        {
            if (!char.IsAsciiDigit(isbn[i]))
            {
                return false;
            }

            sum += (10 - i) * (isbn[i] - '0');
        }

        var check = isbn[9];
        var checkValue = check == 'X' ? 10 : char.IsAsciiDigit(check) ? check - '0' : -1;

        if (checkValue < 0)
        {
            return false;
        }

        return (sum + checkValue) % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        var sum = 0;

        for (var i = 0; i < 13; i++)
        {
            if (!char.IsAsciiDigit(isbn[i]))
            {
                return false;
            }

            var weight = i % 2 == 0 ? 1 : 3;
            sum += weight * (isbn[i] - '0');
        }

        return sum % 10 == 0;
    }
}
