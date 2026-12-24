namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.GetById;

public class GetMembershipPackageByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int DurationDays { get; init; }
    public required decimal Price { get; init; }
    public required string? Description { get; init; }
    public required bool IsEnabled { get; init; }
}
