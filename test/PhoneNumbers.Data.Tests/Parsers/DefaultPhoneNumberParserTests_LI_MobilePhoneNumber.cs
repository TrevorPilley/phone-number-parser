namespace PhoneNumbers.Tests.Parsers;

/// <summary>
/// Contains unit tests for the <see cref="DefaultPhoneNumberParser"/> class for Liechtenstein <see cref="PhoneNumber"/>s.
/// </summary>
public class DefaultPhoneNumberParserTests_LI_MobilePhoneNumber
{
    private static readonly PhoneNumberParser s_parser = DefaultPhoneNumberParser.Create(CountryInfo.Liechtenstein);

    [Theory]
    [InlineData("7700000", "7700000")]
    [InlineData("7999999", "7999999")]
    [InlineData("645000000", "645000000")]
    [InlineData("661199999", "661199999")]
    [InlineData("662000000", "662000000")]
    [InlineData("662999999", "662999999")]
    [InlineData("663700000", "663700000")]
    [InlineData("667099999", "667099999")]
    [InlineData("667200000", "667200000")]
    [InlineData("667299999", "667299999")]
    [InlineData("668000000", "668000000")]
    [InlineData("668999999", "668999999")]
    public void Parse_Known_MobilePhoneNumber(string value, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<MobilePhoneNumber>(phoneNumber);

        var mobilePhoneNumber = (MobilePhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Liechtenstein, mobilePhoneNumber.Country);
        Assert.False(mobilePhoneNumber.IsPager);
        Assert.False(mobilePhoneNumber.IsVirtual);
        Assert.Null(mobilePhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, mobilePhoneNumber.SubscriberNumber);
    }
}
