namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.GetById;

public class GetMembershipPackageByIdQuery : IRequest<GetMembershipPackageByIdQueryDto>
{
    public int Id { get; set; }
}
