namespace PhoneNumbers;

/// <summary>
/// An implementation of <see cref="PhoneNumber"/> which represents a phone number which is not assigned to a geographic area.
/// </summary>
public sealed class NonGeographicPhoneNumber : PhoneNumber, IEquatable<NonGeographicPhoneNumber>
{
    /// <summary>
    /// Initialises a new instance of the <see cref="NonGeographicPhoneNumber"/> class.
    /// </summary>
    /// <param name="phoneNumberHint">The <see cref="PhoneNumberHint"/> for the phone number.</param>
    /// <param name="country">The country the phone number belongs to.</param>
    /// <param name="nationalDestinationCode">The national destination code, if present.</param>
    /// <param name="nationalSignificantNumber">The national significant number.</param>
    /// <param name="subscriberNumber">The subscriber number.</param>
    internal NonGeographicPhoneNumber(
        PhoneNumberHint phoneNumberHint,
        CountryInfo country,
        string? nationalDestinationCode,
        string nationalSignificantNumber,
        string subscriberNumber)
        : base(phoneNumberHint, country, nationalDestinationCode, nationalSignificantNumber, subscriberNumber)
    {
    }

    /// <summary>
    /// The number is only dialled without a trunk prefix.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country and often paired with IsDomesticOnly.</remarks>
    public bool IsDialledWithoutTrunkPrefix =>
        Hint.HasFlag(PhoneNumberHint.DialledWithoutTrunkPrefix);

    /// <summary>
    /// The number can only be dialled domestically.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsDomesticOnly =>
        Hint.HasFlag(PhoneNumberHint.DomesticOnly);

    /// <summary>
    /// The number is a freephone (toll-free) number.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsFreephone =>
        Hint.HasFlag(PhoneNumberHint.Freephone);

    /// <summary>
    /// The number is a machine-to-machine (M2M) number.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsMachineToMachine =>
        Hint.HasFlag(PhoneNumberHint.MachineToMachine);

    /// <summary>
    /// The number is a premium rate number.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsPremiumRate =>
        Hint.HasFlag(PhoneNumberHint.PremiumRate);

    /// <summary>
    /// The number is a shared cost number.
    /// </summary>
    /// <remarks>This is an indication only based upon the data available for each country.</remarks>
    public bool IsSharedCost =>
        Hint.HasFlag(PhoneNumberHint.SharedCost);

    /// <inheritdoc/>
    public override PhoneNumberKind Kind =>
        PhoneNumberKind.NonGeographicPhoneNumber;

    /// <summary>
    /// Determines whether two specified <see cref="NonGeographicPhoneNumber"/> objects are not equal.
    /// </summary>
    /// <param name="phoneNumber1">The first phone number to compare.</param>
    /// <param name="phoneNumber2">The second phone number to compare.</param>
    /// <returns><see langword="true"/> if the specified phone numbers are not equal; otherwise, <see langword="false" />.</returns>
    public static bool operator !=(NonGeographicPhoneNumber? phoneNumber1, NonGeographicPhoneNumber? phoneNumber2) =>
        !(phoneNumber1 == phoneNumber2);

    /// <summary>
    /// Determines whether two specified <see cref="NonGeographicPhoneNumber"/> objects are equal.
    /// </summary>
    /// <param name="phoneNumber1">The first phone number to compare.</param>
    /// <param name="phoneNumber2">The second phone number to compare.</param>
    /// <returns><see langword="true"/> if the specified phone numbers are equal; otherwise, <see langword="false" />.</returns>
    public static bool operator ==(NonGeographicPhoneNumber? phoneNumber1, NonGeographicPhoneNumber? phoneNumber2) =>
        phoneNumber1 is null ? phoneNumber2 is null : phoneNumber1.Equals(phoneNumber2);

    /// <inheritdoc/>
    public override bool Equals(object? obj) =>
        Equals(obj as NonGeographicPhoneNumber);

    /// <inheritdoc/>
    public bool Equals(NonGeographicPhoneNumber? other)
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
