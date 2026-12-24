namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Create;

public class CreateMembershipPackageCommand : IRequest<int>
{
    public required string Name { get; set; }
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }

    /// <summary>
    /// New packages are enabled unless the client sends <c>false</c>.
    /// </summary>
    public bool IsEnabled { get; set; } = true;
}
