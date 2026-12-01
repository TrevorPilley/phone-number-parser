using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;

namespace PhoneNumbers.Parsers;

[DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
internal sealed class NumberRange
{
    private static readonly ConcurrentDictionary<string, NumberRange> s_numberRangeCache = new(StringComparer.Ordinal);

    private readonly long _fromLongValue;
    private readonly bool _isSingleNumber;
    private readonly long _toLongValue;

    private NumberRange(string from, string to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
#pragma warning disable S3236
        ArgumentOutOfRangeException.ThrowIfLessThan(to.Length, from.Length, $"The 'to' value '{to}' must be the same length or longer than the 'from' value '{from}'");
#pragma warning restore S3236

        (From, To) = (from, to);
        _isSingleNumber = From.Equals(To, StringComparison.Ordinal);

        if (!_isSingleNumber)
        {
            _fromLongValue = long.Parse(From, CultureInfo.InvariantCulture);
            _toLongValue = long.Parse(To, CultureInfo.InvariantCulture);

#pragma warning disable S3236
            ArgumentOutOfRangeException.ThrowIfLessThan(_toLongValue, _fromLongValue, nameof(to));
#pragma warning restore S3236
        }
    }

    internal string From { get; }

    internal string To { get; }

    internal static NumberRange Create(string value) =>
        s_numberRangeCache.GetOrAdd(
            value,
            x =>
            {
                var separatorIndex = x.IndexOf(Chars.Hyphen, StringComparison.Ordinal);

                if (separatorIndex == -1)
                {
                    return new NumberRange(x, x);
                }

                if (separatorIndex != x.LastIndexOf(Chars.Hyphen, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException($"A number range must be expressed as either X or X-X, the value '{x}' is invalid");
                }

                return new NumberRange(
                    x[0..separatorIndex],
                    x[(separatorIndex + 1)..]);
            });

    internal bool Contains(ReadOnlySpan<char> value)
    {
        if (_isSingleNumber)
        {
            return value.Equals(From, StringComparison.Ordinal);
        }

        // Short circuit, since all values are significant, '000' is not within '0000' to '9999'.
        if (value.Length < From.Length || value.Length > To.Length)
        {
            return false;
        }

        var longValue = long.Parse(value, CultureInfo.InvariantCulture);

        return longValue >= _fromLongValue && longValue <= _toLongValue;
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    private string GetDebuggerDisplay() =>
        _isSingleNumber ? From : $"{From}-{To}";
}
