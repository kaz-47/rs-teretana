namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.GetById;

public class GetMembershipPackageByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetMembershipPackageByIdQuery, GetMembershipPackageByIdQueryDto>
{
    public async Task<GetMembershipPackageByIdQueryDto> Handle(GetMembershipPackageByIdQuery request, CancellationToken ct)
    {
        var package = await ctx.MembershipPackages
            .Where(x => x.Id == request.Id)
            .Select(x => new GetMembershipPackageByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                DurationDays = x.DurationDays,
                Price = x.Price,
                Description = x.Description,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (package is null)
            throw new MarketNotFoundException($"Paket (ID={request.Id}) nije pronađen.");

        return package;
    }
}
