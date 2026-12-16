namespace PhoneNumbers.Tests.Parsers;

/// <summary>
/// Contains unit tests for the <see cref="DefaultPhoneNumberParser"/> class for Thailand <see cref="PhoneNumber"/>s.
/// </summary>
public class DefaultPhoneNumberParserTests_TH_GeographicNumber
{
    private static readonly PhoneNumberParser s_parser = DefaultPhoneNumberParser.Create(CountryInfo.Thailand);

    [Theory]
    [InlineData("010000000", "10", "000000", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("010999999", "10", "999999", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("016000000", "16", "000000", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("016999999", "16", "999999", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("018000000", "18", "000000", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("018999999", "18", "999999", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    public void Parse_Known_GeographicPhoneNumber_1X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("029000000", "29", "000000", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    [InlineData("029999999", "29", "999999", "Bangkok and vicinity: Nonthaburi, Pathum Thani and Samut Prakarn")]
    public void Parse_Known_GeographicPhoneNumber_2X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("032000000", "32", "000000", "Ratchaburi, Phetchaburi and Prachuap Khirikhan")]
    [InlineData("032999999", "32", "999999", "Ratchaburi, Phetchaburi and Prachuap Khirikhan")]
    [InlineData("033000000", "33", "000000", "Chacheongsao, Rayong and Chon Buri")]
    [InlineData("033999999", "33", "999999", "Chacheongsao, Rayong and Chon Buri")]
    [InlineData("034000000", "34", "000000", "Nakhon Pathom, Samut Sakhon, Kanchanaburi and Samut Songkhram")]
    [InlineData("034999999", "34", "999999", "Nakhon Pathom, Samut Sakhon, Kanchanaburi and Samut Songkhram")]
    [InlineData("035000000", "35", "000000", "Pranakhon Sri Ayutthaya, Suphan Buri and Ang Thong")]
    [InlineData("035999999", "35", "999999", "Pranakhon Sri Ayutthaya, Suphan Buri and Ang Thong")]
    [InlineData("036000000", "36", "000000", "Saraburi, Lopburi and Singburi")]
    [InlineData("036999999", "36", "999999", "Saraburi, Lopburi and Singburi")]
    [InlineData("037000000", "37", "000000", "Prachin Buri, Sa Kaeo and Nakhon Nayok")]
    [InlineData("037999999", "37", "999999", "Prachin Buri, Sa Kaeo and Nakhon Nayok")]
    [InlineData("038000000", "38", "000000", "Chacheongsao, Rayong and Chon Buri")]
    [InlineData("038999999", "38", "999999", "Chacheongsao, Rayong and Chon Buri")]
    [InlineData("039000000", "39", "000000", "Chanthaburi and Trat")]
    [InlineData("039999999", "39", "999999", "Chanthaburi and Trat")]
    public void Parse_Known_GeographicPhoneNumber_3X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("042000000", "42", "000000", "Udon Thani, Bueng Kan, Nhongbua Lamphu, Nong Khai, Nakhon Phanom, Mukdahan, Sakon Nakhon and Loei")]
    [InlineData("042999999", "42", "999999", "Udon Thani, Bueng Kan, Nhongbua Lamphu, Nong Khai, Nakhon Phanom, Mukdahan, Sakon Nakhon and Loei")]
    [InlineData("043000000", "43", "000000", "Khon Kean, Roi Et, Maha Sarakham and Kalasin")]
    [InlineData("043999999", "43", "999999", "Khon Kean, Roi Et, Maha Sarakham and Kalasin")]
    [InlineData("044000000", "44", "000000", "Nakhon Ratchasima, Surin, Buriram and Chaiyaphum")]
    [InlineData("044999999", "44", "999999", "Nakhon Ratchasima, Surin, Buriram and Chaiyaphum")]
    [InlineData("045000000", "45", "000000", "Ubon Ratchathani, Amnat Charoen, Srisaket and Yasothon")]
    [InlineData("045999999", "45", "999999", "Ubon Ratchathani, Amnat Charoen, Srisaket and Yasothon")]
    public void Parse_Known_GeographicPhoneNumber_4X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("052000000", "52", "000000", "Chiang Mai, Lamphun, Mae Hong Son and Chiang Rai")]
    [InlineData("052999999", "52", "999999", "Chiang Mai, Lamphun, Mae Hong Son and Chiang Rai")]
    [InlineData("053000000", "53", "000000", "Chiang Mai, Lamphun, Mae Hong Son and Chiang Rai")]
    [InlineData("053999999", "53", "999999", "Chiang Mai, Lamphun, Mae Hong Son and Chiang Rai")]
    [InlineData("054000000", "54", "000000", "Lampang, Phayao, Phrae and Nan")]
    [InlineData("054999999", "54", "999999", "Lampang, Phayao, Phrae and Nan")]
    [InlineData("055000000", "55", "000000", "Phitsanulok, Uttaradit, Tak, Sukhothai and Kamphaeng Phe")]
    [InlineData("055999999", "55", "999999", "Phitsanulok, Uttaradit, Tak, Sukhothai and Kamphaeng Phe")]
    [InlineData("056000000", "56", "000000", "Nakhon Sawan, Uthai Thani, Phichit Chainat and Phetchabun")]
    [InlineData("056999999", "56", "999999", "Nakhon Sawan, Uthai Thani, Phichit Chainat and Phetchabun")]
    public void Parse_Known_GeographicPhoneNumber_5X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("073000000", "73", "000000", "Yala, Pattani and Narathiwat")]
    [InlineData("073999999", "73", "999999", "Yala, Pattani and Narathiwat")]
    [InlineData("074000000", "74", "000000", "Songkla, Phattalung and Satun")]
    [InlineData("074999999", "74", "999999", "Songkla, Phattalung and Satun")]
    [InlineData("075000000", "75", "000000", "Trang, Nakhon Sri Thammarat and Krabi")]
    [InlineData("075999999", "75", "999999", "Trang, Nakhon Sri Thammarat and Krabi")]
    [InlineData("076000000", "76", "000000", "Phuket and Phang-nga")]
    [InlineData("076999999", "76", "999999", "Phuket and Phang-nga")]
    [InlineData("077000000", "77", "000000", "Surat Thani, Chumpon and Ranong")]
    [InlineData("077999999", "77", "999999", "Surat Thani, Chumpon and Ranong")]
    public void Parse_Known_GeographicPhoneNumber_7X_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<GeographicPhoneNumber>(phoneNumber);

        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Thailand, geographicPhoneNumber.Country);
        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);
        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);
    }
}
