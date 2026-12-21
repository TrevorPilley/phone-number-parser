using System.Collections.Concurrent;

namespace PhoneNumbers.Formatters.FormatProviders;

/// <summary>
/// A <see cref="PhoneNumberFormatProvider"/> for numbers which returns a mask based upon '{NDC}{space}{SN}',
/// prefixing the trunk prefix where appropriate.
/// </summary>
/// <remarks>
/// It caters for trunk prefixes, and whether the NDC is optional.
/// </remarks>
internal class SimplePhoneNumberFormatProvider : PhoneNumberFormatProvider
{
    private readonly ConcurrentDictionary<ValueTuple<int, int>, string> _maskCache = new();

    protected SimplePhoneNumberFormatProvider(Dictionary<ValueTuple<int, int>, string>? commonMasks = null)
    {
        if (commonMasks is not null)
        {
            _maskCache = new(commonMasks);
        }
    }

    internal static PhoneNumberFormatProvider Default { get; } = new SimplePhoneNumberFormatProvider();

    protected override string ProvideFormat(PhoneNumber phoneNumber, bool international)
    {
        var ndcLength = phoneNumber.NationalDestinationCode?.Length ?? 0;
        var snLength = phoneNumber.SubscriberNumber.Length;

        var initialMask = _maskCache.GetOrAdd(
            ValueTuple.Create(ndcLength, snLength),
            x => GenerateMask(x.Item1, x.Item2));

        if (international ||
            (!phoneNumber.IsDialledWithTrunkPrefix() && !phoneNumber.HasNationalDestinationCode))
        {
            return initialMask;
        }

        var trunkPrefix = phoneNumber.IsDialledWithTrunkPrefix() ? phoneNumber.Country.TrunkPrefix : null;
        var ndcIsOptional = phoneNumber.NdcIsOptional();
        var maskLength = initialMask.Length
            + (trunkPrefix?.Length ?? 0)
            + (ndcIsOptional ? 2 : 0);

        Span<char> mask = stackalloc char[maskLength];
        var maskPosition = 0;

        if (ndcIsOptional)
        {
            mask[maskPosition++] = Chars.OpenParenthesis;
        }

        if (trunkPrefix is not null)
        {
            foreach (var character in trunkPrefix)
            {
                mask[maskPosition++] = character;
            }
        }

        for (var i = 0; i < initialMask.Length; i++)
        {
            if (ndcIsOptional && i == ndcLength)
            {
                mask[maskPosition++] = Chars.CloseParenthesis;
            }

            mask[maskPosition++] = initialMask[i];
        }

        return mask.ToString();
    }
}
