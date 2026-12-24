namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Delete;

public class DeleteMembershipPackageCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
