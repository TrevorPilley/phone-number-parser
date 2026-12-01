namespace PhoneNumbers.Parsers;

/// <summary>
/// The default <see cref="PhoneNumberParser"/>.
/// </summary>
/// <remarks>
/// Depending on the complexity of the country phone numbering, this can be a base class where
/// ParseAreaAndNumber is overridden or used on its own.
/// </remarks>
internal class DefaultPhoneNumberParser : PhoneNumberParser
{
    /// <summary>
    /// Initialises a new instance of the <see cref="DefaultPhoneNumberParser"/> class.
    /// </summary>
    /// <param name="countryInfo">The <see cref="CountryInfo"/> of the country for the parser.</param>
    /// <param name="countryNumbers">The <see cref="CountryNumber"/>s for the country.</param>
    /// <remarks>The constructor is internal for unit tests only.</remarks>
    internal DefaultPhoneNumberParser(CountryInfo countryInfo, List<CountryNumber> countryNumbers)
        : base(countryInfo)
        => CountryNumbers = countryNumbers ?? throw new ArgumentNullException(nameof(countryNumbers));

    /// <summary>
    /// Gets the <see cref="CountryNumber"/>s for the country.
    /// </summary>
    protected List<CountryNumber> CountryNumbers { get; }

    /// <summary>
    /// Creates an instance of the <see cref="DefaultPhoneNumberParser"/> class.
    /// </summary>
    /// <returns>The created <see cref="PhoneNumberParser"/>.</returns>
    internal static PhoneNumberParser Create(CountryInfo countryInfo) =>
        new DefaultPhoneNumberParser(countryInfo, ResourceUtility.ReadCountryNumbers($"{countryInfo.Iso3166Alpha2Code}.txt"));

    /// <summary>
    /// Parses the national destination code, subscriber number and respective <see cref="CountryNumber"/>.
    /// </summary>
    /// <remarks>By the time this method is called, nsnValue will have been validated against the <see cref="CountryInfo"/>.NsnLengths and contain digits only.</remarks>
    protected virtual (string? NationalDestinationCode, string? SubscriberNumber, CountryNumber? CountryNumber) ParseNdcAndSn(ReadOnlySpan<char> nsnValue)
    {
        if (Country.HasNationalDestinationCodes)
        {
            foreach (var len in Country.NdcLengths)
            {
                if (len > nsnValue.Length)
                {
                    continue;
                }

                // Necessary as some countries (e.g. Türkiye) have NDCs but also have some SNs without NDCs.
                var ndc = len > 0 ? nsnValue[0..len] : default;
                var sn = !ndc.IsEmpty ? nsnValue[len..] : nsnValue;

                foreach (var countryNumber in CountryNumbers)
                {
                    if ((ndc.IsEmpty || countryNumber.NationalDestinationCodeRanges.ContainsAny(ndc)) &&
                        countryNumber.SubscriberNumberRanges.ContainsAny(sn))
                    {
                        return (ndc.IsEmpty ? null : ndc.ToString(), sn.ToString(), countryNumber);
                    }
                }
            }
        }
        else
        {
            var sn = nsnValue;
            CountryNumber? countryNumber = null;
            foreach (var candidate in CountryNumbers)
            {
                if (candidate.SubscriberNumberRanges.ContainsAny(sn))
                {
                    countryNumber = candidate;
                    break;
                }
            }

            return (null, sn.ToString(), countryNumber);
        }

        return (null, null, null);
    }

    /// <inheritdoc/>
    /// <remarks>By the time this method is called, nsnValue will have been validated against the <see cref="CountryInfo"/>.NsnLengths and contain digits only.</remarks>
    protected override ParseResult ParseNsn(string nsnValue)
    {
        var ndcAndSn = ParseNdcAndSn(nsnValue);

        return (ndcAndSn.CountryNumber?.Kind) switch
        {
            PhoneNumberKind.GeographicPhoneNumber =>
                ParseResult.Success(
                    new GeographicPhoneNumber(ndcAndSn.CountryNumber.Hint)
                    {
                        Country = Country,
                        GeographicArea = ndcAndSn.CountryNumber.GeographicArea!,
                        NationalDestinationCode = ndcAndSn.NationalDestinationCode!,
                        NationalSignificantNumber = nsnValue,
                        SubscriberNumber = ndcAndSn.SubscriberNumber!,
                    }),

            PhoneNumberKind.MobilePhoneNumber =>
                ParseResult.Success(
                    new MobilePhoneNumber(ndcAndSn.CountryNumber.Hint)
                    {
                        Country = Country,
                        NationalDestinationCode = ndcAndSn.NationalDestinationCode!,
                        NationalSignificantNumber = nsnValue,
                        SubscriberNumber = ndcAndSn.SubscriberNumber!,
                    }),

            PhoneNumberKind.NonGeographicPhoneNumber =>
                ParseResult.Success(
                    new NonGeographicPhoneNumber(ndcAndSn.CountryNumber.Hint)
                    {
                        Country = Country,
                        NationalDestinationCode = ndcAndSn.NationalDestinationCode!,
                        NationalSignificantNumber = nsnValue,
                        SubscriberNumber = ndcAndSn.SubscriberNumber!,
                    }),

            _ => base.ParseNsn(nsnValue),
        };
    }
}
