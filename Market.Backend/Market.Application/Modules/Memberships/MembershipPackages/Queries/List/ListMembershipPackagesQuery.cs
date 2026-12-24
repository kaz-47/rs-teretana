namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.List;

public sealed class ListMembershipPackagesQuery : BasePagedQuery<ListMembershipPackagesQueryDto>
{
    /// <summary>Search by package name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>true = only active, false = only inactive, null = all packages. (optional)</summary>
    public bool? OnlyEnabled { get; init; }
}
