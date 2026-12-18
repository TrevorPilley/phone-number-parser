namespace PhoneNumbers;

/// <summary>
/// An implementation of <see cref="PhoneNumber"/> which represents a mobile phone number.
/// </summary>
public sealed class MobilePhoneNumber : PhoneNumber, IEquatable<MobilePhoneNumber>
{
    /// <summary>
    /// Initialises a new instance of the <see cref="MobilePhoneNumber"/> class.
    /// </summary>
    /// <param name="phoneNumberHint">The <see cref="PhoneNumberHint"/> for the phone number.</param>
    /// <param name="country">The country the phone number belongs to.</param>
    /// <param name="nationalDestinationCode">The national destination code, if present.</param>
    /// <param name="nationalSignificantNumber">The national significant number.</param>
    /// <param name="subscriberNumber">The subscriber number.</param>
    internal MobilePhoneNumber(
        PhoneNumberHint phoneNumberHint,
        CountryInfo country,
        string? nationalDestinationCode,
        string nationalSignificantNumber,
        string subscriberNumber)
        : base(phoneNumberHint, country, nationalDestinationCode, nationalSignificantNumber, subscriberNumber)
    {
    }

    /// <summary>
    /// The mobile number is likely for a pager.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsPager =>
        Hint.HasFlag(PhoneNumberHint.Pager);

    /// <summary>
    /// The mobile number is likely a virtual number.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country (see https://en.wikipedia.org/wiki/Virtual_number for further details).</remarks>
    public bool IsVirtual =>
        Hint.HasFlag(PhoneNumberHint.Virtual);

    /// <inheritdoc/>
    public override PhoneNumberKind Kind =>
        PhoneNumberKind.MobilePhoneNumber;

    /// <summary>
    /// Determines whether two specified <see cref="MobilePhoneNumber"/> objects are not equal.
    /// </summary>
    /// <param name="phoneNumber1">The first phone number to compare.</param>
    /// <param name="phoneNumber2">The second phone number to compare.</param>
    /// <returns><see langword="true"/> if the specified phone numbers are not equal; otherwise, <see langword="false" />.</returns>
    public static bool operator !=(MobilePhoneNumber? phoneNumber1, MobilePhoneNumber? phoneNumber2) =>
        !(phoneNumber1 == phoneNumber2);

    /// <summary>
    /// Determines whether two specified <see cref="MobilePhoneNumber"/> objects are equal.
    /// </summary>
    /// <param name="phoneNumber1">The first phone number to compare.</param>
    /// <param name="phoneNumber2">The second phone number to compare.</param>
    /// <returns><see langword="true"/> if the specified phone numbers are equal; otherwise, <see langword="false" />.</returns>
    public static bool operator ==(MobilePhoneNumber? phoneNumber1, MobilePhoneNumber? phoneNumber2) =>
        phoneNumber1 is null ? phoneNumber2 is null : phoneNumber1.Equals(phoneNumber2);

    /// <inheritdoc/>
    public override bool Equals(object? obj) =>
        Equals(obj as MobilePhoneNumber);

    /// <inheritdoc/>
    public bool Equals(MobilePhoneNumber? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        // The National Significant Number (NSN) must be unique within a numbering plan so only
        // where the countries match and the NSNs match they are the the same phone number.
        return Country.Equals(other.Country) &&
            NationalSignificantNumber.Equals(other.NationalSignificantNumber, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public override int GetHashCode() =>
        HashCode.Combine(Country, NationalSignificantNumber);
}
