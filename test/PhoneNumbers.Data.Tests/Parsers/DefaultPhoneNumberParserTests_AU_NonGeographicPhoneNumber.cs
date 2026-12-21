namespace PhoneNumbers.Tests.Parsers;

/// <summary>
/// Contains unit tests for the <see cref="DefaultPhoneNumberParser"/> class for Australia <see cref="PhoneNumber"/>s.
/// </summary>
public class DefaultPhoneNumberParserTests_AU_NonGeographicPhoneNumber
{
    private static readonly PhoneNumberParser s_parser = DefaultPhoneNumberParser.Create(CountryInfo.Australia);

    [Theory]
    [InlineData("1802000", "1802000")]
    [InlineData("1809999", "1809999")]
    [InlineData("1801000000", "1801000000")]
    [InlineData("1801999999", "1801999999")]
    public void Parse_Known_NonGeographicPhoneNumber_DomesticOnlyFreephoneDialledWithoutTrunkPrefix(string value, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);

        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Australia, nonGeographicPhoneNumber.Country);
        Assert.True(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);
        Assert.True(nonGeographicPhoneNumber.IsDomesticOnly);
        Assert.True(nonGeographicPhoneNumber.IsFreephone);
        Assert.False(nonGeographicPhoneNumber.IsMachineToMachine);
        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);
        Assert.False(nonGeographicPhoneNumber.IsSharedCost);
        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("1800000000", "1800000000")]
    [InlineData("1800999999", "1800999999")]
    public void Parse_Known_NonGeographicPhoneNumber_FreephoneDialledWithoutTrunkPrefix(string value, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);

        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Australia, nonGeographicPhoneNumber.Country);
        Assert.True(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);
        Assert.False(nonGeographicPhoneNumber.IsDomesticOnly);
        Assert.True(nonGeographicPhoneNumber.IsFreephone);
        Assert.False(nonGeographicPhoneNumber.IsMachineToMachine);
        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);
        Assert.False(nonGeographicPhoneNumber.IsSharedCost);
        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("09000000000", "900", "0000000")]
    [InlineData("09009999999", "900", "9999999")]
    [InlineData("09100000000", "910", "0000000")]
    [InlineData("09109999999", "910", "9999999")]
    [InlineData("09200000000", "920", "0000000")]
    [InlineData("09209999999", "920", "9999999")]
    [InlineData("09300000000", "930", "0000000")]
    [InlineData("09309999999", "930", "9999999")]
    [InlineData("09400000000", "940", "0000000")]
    [InlineData("09409999999", "940", "9999999")]
    public void Parse_Known_NonGeographicPhoneNumber_MachineToMachine(string value, string NationalDestinationCode, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);

        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Australia, nonGeographicPhoneNumber.Country);
        Assert.False(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);
        Assert.False(nonGeographicPhoneNumber.IsDomesticOnly);
        Assert.False(nonGeographicPhoneNumber.IsFreephone);
        Assert.True(nonGeographicPhoneNumber.IsMachineToMachine);
        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);
        Assert.False(nonGeographicPhoneNumber.IsSharedCost);
        Assert.Equal(NationalDestinationCode, nonGeographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("1900000000", "1900000000")]
    [InlineData("1900999999", "1900999999")]
    [InlineData("1910000000", "1910000000")]
    [InlineData("1910999999", "1910999999")]
    [InlineData("1920000000", "1920000000")]
    [InlineData("1920999999", "1920999999")]
    public void Parse_Known_NonGeographicPhoneNumber_MachineToMachineDialledWithoutTrunkPrefix(string value, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);

        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Australia, nonGeographicPhoneNumber.Country);
        Assert.True(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);
        Assert.False(nonGeographicPhoneNumber.IsDomesticOnly);
        Assert.False(nonGeographicPhoneNumber.IsFreephone);
        Assert.True(nonGeographicPhoneNumber.IsMachineToMachine);
        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);
        Assert.False(nonGeographicPhoneNumber.IsSharedCost);
        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);
    }

    [Theory]
    [InlineData("131000", "131000")]
    [InlineData("139999", "139999")]
    [InlineData("1300000000", "1300000000")]
    [InlineData("1309999999", "1309999999")]
    public void Parse_Known_NonGeographicPhoneNumber_DialledWithoutTrunkPrefix(string value, string subscriberNumber)
    {
        var parseResult = s_parser.Parse(value);
        parseResult.ThrowIfFailure();

        var phoneNumber = parseResult.PhoneNumber;

        Assert.NotNull(phoneNumber);
        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);

        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;
        Assert.Equal(CountryInfo.Australia, nonGeographicPhoneNumber.Country);
        Assert.True(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);
        Assert.False(nonGeographicPhoneNumber.IsDomesticOnly);
        Assert.False(nonGeographicPhoneNumber.IsFreephone);
        Assert.False(nonGeographicPhoneNumber.IsMachineToMachine);
        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);
        Assert.False(nonGeographicPhoneNumber.IsSharedCost);
        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);
        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);
    }
}
