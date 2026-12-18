namespace PhoneNumbers;

/// <summary>
/// The usage hint for a phone number.
/// </summary>
[System.Flags]
public enum PhoneNumberHint
{
    /// <summary>
    /// The phone number has no additional attribute.
    /// </summary>
    None = 0,

    /// <summary>
    /// Although the country allows local dialling (subscriber number only), the national
    /// destination code is closed and requires the full national number to be dialled
    /// due to number shortages.
    /// </summary>
    NationalDiallingOnly = 1 << 0,

    /// <summary>
    /// The number is likely a virtual number.
    /// </summary>
    Virtual = 1 << 1,

    /// <summary>
    /// The number is likely for a pager.
    /// </summary>
    Pager = 1 << 2,

    /// <summary>
    /// The number is a freephone (toll-free) number.
    /// </summary>
    Freephone = 1 << 3,

    /// <summary>
    /// The number is a premium rate number.
    /// </summary>
    PremiumRate = 1 << 4,

    /// <summary>
    /// The number is a shared cost number.
    /// </summary>
    SharedCost = 1 << 5,

    /// <summary>
    /// The number is a machine-to-machine (M2M) number.
    /// </summary>
    MachineToMachine = 1 << 6,

    /// <summary>
    /// The number can only be dialled domestically.
    /// </summary>
    DomesticOnly = 1 << 7,

    /// <summary>
    /// The number can only be dialled without a trunk prefix.
    /// </summary>
    DialledWithoutTrunkPrefix = 1 << 8,
}
