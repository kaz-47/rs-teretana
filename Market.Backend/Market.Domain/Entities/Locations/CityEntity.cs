using Market.Domain.Common;

namespace Market.Domain.Entities.Locations;

/// <summary>
/// Represents a city in Bosnia and Herzegovina. Members and suppliers will reference it.
/// </summary>
public class CityEntity : BaseEntity
{
    /// <summary>
    /// Name of the city.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Postal code, e.g. "71380". Stored as text because it is an identifier, not a number to calculate with.
    /// </summary>
    public string PostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;

        public const int PostalCodeMaxLength = 10;
    }
}
