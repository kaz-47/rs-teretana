namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.List;

public sealed class ListMembershipPackagesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int DurationDays { get; init; }
    public required decimal Price { get; init; }
    public required string? Description { get; init; }
    public required bool IsEnabled { get; init; }
}
