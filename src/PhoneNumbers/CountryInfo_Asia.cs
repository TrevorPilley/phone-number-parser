using PhoneNumbers.Formatters.FormatProviders;

namespace PhoneNumbers;

public partial class CountryInfo
{
    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Hong Kong.
    /// </summary>
    public static CountryInfo HongKong { get; } = new()
    {
        CallingCode = "852",
        Continent = Asia,
        FullName = "Hong Kong Special Administrative Region of the People's Republic of China",
        InternationalCallPrefix = "001", // Standard prefix for default carrier, but carrier dependent.
        Iso3166Alpha2Code = "HK",
        Iso3166Alpha3Code = "HKG",
        Name = "Hong Kong",
        NsnLengths = s_nsn_8_9_11_12,
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Jordan.
    /// </summary>
    public static CountryInfo Jordan { get; } = new()
    {
        CallingCode = "962",
        Continent = Asia,
        FormatProvider = SimplePhoneNumberFormatProvider.Default,
        FullName = "Hashemite Kingdom of Jordan",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "JO",
        Iso3166Alpha3Code = "JOR",
        Name = "Jordan",
        NdcLengths = s_ndc_1,
        NsnLengths = s_nsn_8_9,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Macao (Macau).
    /// </summary>
    public static CountryInfo Macao { get; } = new()
    {
        CallingCode = "853",
        Continent = Asia,
        FullName = "Macao Special Administrative Region of the People's Republic of China",
        Iso3166Alpha2Code = "MO",
        Iso3166Alpha3Code = "MAC",
        Name = "Macao",
        NsnLengths = s_nsn_8,
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Oman.
    /// </summary>
    public static CountryInfo Oman { get; } = new()
    {
        CallingCode = "968",
        Continent = Asia,
        FormatProvider = BasicPhoneNumberFormatProvider.Instance,
        FullName = "Sultanate of Oman",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "OM",
        Iso3166Alpha3Code = "OMN",
        Name = "Oman",
        NsnLengths = s_nsn_8_12,
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Qatar.
    /// </summary>
    public static CountryInfo Qatar { get; } = new()
    {
        CallingCode = "974",
        Continent = Asia,
        FormatProvider = BasicPhoneNumberFormatProvider.Instance,
        FullName = "State of Qatar",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "QA",
        Iso3166Alpha3Code = "QAT",
        Name = "Qatar",
        NsnLengths = s_nsn_7_8_10,
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Saudi Arabia.
    /// </summary>
    public static CountryInfo SaudiArabia { get; } = new()
    {
        AllowsLocalGeographicDialling = true,
        CallingCode = "966",
        Continent = Asia,
        FullName = "Kingdom of Saudi Arabia",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "SA",
        Iso3166Alpha3Code = "SAU",
        Name = "Saudi Arabia",
        NdcLengths = s_ndc_4_3_2,
        NsnLengths = s_nsn_8_9_10_11_12,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Singapore.
    /// </summary>
    public static CountryInfo Singapore { get; } = new()
    {
        CallingCode = "65",
        Continent = Asia,
        FullName = "Republic of Singapore",
        InternationalCallPrefix = "000", // Standard prefix for default carrier, but carrier dependent.
        Iso3166Alpha2Code = "SG",
        Iso3166Alpha3Code = "SGP",
        Name = "Singapore",
        NsnLengths = s_nsn_8_10_11,
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Taiwan.
    /// </summary>
    public static CountryInfo Taiwan { get; } = new()
    {
        AllowsLocalGeographicDialling = true,
        CallingCode = "886",
        Continent = Asia,
        FullName = "Republic of China",
        InternationalCallPrefix = "00x", // Standard prefix for default carrier, but carrier dependent (typically 002, 005, 006, 007, 009).
        Iso3166Alpha2Code = "TW",
        Iso3166Alpha3Code = "TWN",
        Name = "Taiwan",
        NdcLengths = s_ndc_3_2_1,
        NsnLengths = s_nsn_8_9,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Thailand.
    /// </summary>
    public static CountryInfo Thailand { get; } = new()
    {
        CallingCode = "66",
        Continent = Asia,
        FullName = "Kingdom of Thailand",
        Iso3166Alpha2Code = "TH",
        Iso3166Alpha3Code = "THA",
        Name = "Thailand",
        NdcLengths = s_ndc_2_1,
        NsnLengths = s_nsn_8_9,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Türkiye.
    /// </summary>
    public static CountryInfo Turkiye { get; } = new()
    {
        CallingCode = "90",
        Continent = Asia,
        FormatProvider = TRPhoneNumberFormatProvider.Instance,
        FullName = "Republic of Türkiye",
        IsNatoMember = true,
        Iso3166Alpha2Code = "TR",
        Iso3166Alpha3Code = "TUR",
        IsOecdMember = true,
        Name = "Türkiye",
        NdcLengths = s_ndc_3_0,
        NsnLengths = s_nsn_7_10,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for United Arab Emirates.
    /// </summary>
    public static CountryInfo UnitedArabEmirates { get; } = new()
    {
        AllowsLocalGeographicDialling = true,
        CallingCode = "971",
        Continent = Asia,
        FullName = "United Arab Emirates",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "AE",
        Iso3166Alpha3Code = "ARE",
        Name = "United Arab Emirates",
        NdcLengths = s_ndc_3_2_1,
        NsnLengths = s_nsn_5_6_7_8_9_10_11_12,
        TrunkPrefix = "0",
    };

    /// <summary>
    /// Gets the <see cref="CountryInfo"/> for Yemen.
    /// </summary>
    public static CountryInfo Yemen { get; } = new()
    {
        CallingCode = "967",
        Continent = Asia,
        FormatProvider = YEPhoneNumberFormatProvider.Instance,
        FullName = "Republic of Yemen",
        IsArabLeagueMember = true,
        Iso3166Alpha2Code = "YE",
        Iso3166Alpha3Code = "YEM",
        Name = "Yemen",
        NdcLengths = s_ndc_2_1,
        NsnLengths = s_nsn_7_8_9,
        TrunkPrefix = "0",
    };
}
