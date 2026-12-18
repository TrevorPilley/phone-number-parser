using System.Reflection;

namespace PhoneNumbers.Parsers;

internal static class ResourceUtility
{
    // The file format is as follows (spaces for readability, not present in the file):
    // Kind | NDC Range(s) | Geographic Area | SN Range(s) | Hints
    internal static List<CountryNumber> ReadCountryNumbers(string name) =>
        [.. ReadLines(name)
            .Select(x => x.Split(Chars.Pipe))
            .Select(x =>
            {
                System.Diagnostics.Debug.Assert(x.Length == 5);
                System.Diagnostics.Debug.Assert(x[0].Length == 1);

                return new CountryNumber(
                    x[2].Length > 0 ? x[2] : null,
                    ParseNumberHints(x[4]),
                    ParseNumberKind(x[0][0]),
                    x[1].Length > 0 ? ParseNumberRanges(x[1]) : null,
                    ParseNumberRanges(x[3]));
            })];

    private static PhoneNumberHint ParseNumberHint(char value) =>
        value switch
        {
            'D' => PhoneNumberHint.DomesticOnly,
            'F' => PhoneNumberHint.Freephone,
            'M' => PhoneNumberHint.MachineToMachine,
            'N' => PhoneNumberHint.NationalDiallingOnly,
            'P' => PhoneNumberHint.Pager,
            'R' => PhoneNumberHint.PremiumRate,
            'S' => PhoneNumberHint.SharedCost,
            'V' => PhoneNumberHint.Virtual,
            'W' => PhoneNumberHint.DialledWithoutTrunkPrefix,
            _ => throw new NotSupportedException(value.ToString()),
        };

    private static PhoneNumberHint ParseNumberHints(string value)
    {
        var hint = PhoneNumberHint.None;

        foreach (var character in value)
        {
            if (character != Chars.Comma)
            {
                hint |= ParseNumberHint(character);
            }
        }

        return hint;
    }

    private static PhoneNumberKind ParseNumberKind(char value) =>
        value switch
        {
            'G' => PhoneNumberKind.GeographicPhoneNumber,
            'M' => PhoneNumberKind.MobilePhoneNumber,
            'N' => PhoneNumberKind.NonGeographicPhoneNumber,
            _ => throw new NotSupportedException(value.ToString()),
        };

    private static List<NumberRange> ParseNumberRanges(string value) =>
        [.. value
            .Split(Chars.Comma)
            .Select(NumberRange.Create)];

    private static IEnumerable<string> ReadLines(string name)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = assembly.GetManifestResourceNames()
            .Single(x => x.EndsWith(name, StringComparison.Ordinal));

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Length == 0)
            {
                continue;
            }

            if (line[0] != Chars.Hash)
            {
                yield return line;
            }
        }
    }
}
