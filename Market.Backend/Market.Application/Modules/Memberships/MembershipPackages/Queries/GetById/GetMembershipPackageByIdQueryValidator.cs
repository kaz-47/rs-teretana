namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.GetById;

public sealed class GetMembershipPackageByIdQueryValidator : AbstractValidator<GetMembershipPackageByIdQuery>
{
    public GetMembershipPackageByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
