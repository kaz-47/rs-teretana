namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Update;

public sealed class UpdateMembershipPackageCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int DurationDays { get; set; }
    public required decimal Price { get; set; }
    public string? Description { get; set; }
    public required bool IsEnabled { get; set; }
}
