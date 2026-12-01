namespace PhoneNumbers.Parsers;

internal static class NumberRangeExtensions
{
    internal static bool ContainsAny(this List<NumberRange>? ranges, ReadOnlySpan<char> value)
    {
        if (ranges is null)
        {
            return false;
        }

        foreach (var range in ranges)
        {
            if (range.Contains(value))
            {
                return true;
            }
        }

        return false;
    }
}
