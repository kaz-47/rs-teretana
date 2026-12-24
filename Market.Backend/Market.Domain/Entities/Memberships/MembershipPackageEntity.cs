using Market.Domain.Common;

namespace Market.Domain.Entities.Memberships;

/// <summary>
/// Represents a membership package the gym sells (e.g. a monthly membership).
/// </summary>
public class MembershipPackageEntity : BaseEntity
{
    /// <summary>
    /// Name of the package.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// How many days a membership bought with this package is valid.
    /// </summary>
    public int DurationDays { get; set; }

    /// <summary>
    /// Price of the package in the base currency (KM).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Package description. (optional)
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the package can be sold.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;

        public const int DescriptionMaxLength = 500;

        public const int DurationDaysMin = 1;

        public const int DurationDaysMax = 366;

        public const int PricePrecision = 18;

        public const int PriceScale = 2;
    }
}
