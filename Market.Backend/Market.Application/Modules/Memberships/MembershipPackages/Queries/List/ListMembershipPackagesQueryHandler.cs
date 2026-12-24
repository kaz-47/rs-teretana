namespace Market.Application.Modules.Memberships.MembershipPackages.Queries.List;

public sealed class ListMembershipPackagesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListMembershipPackagesQuery, PageResult<ListMembershipPackagesQueryDto>>
{
    public async Task<PageResult<ListMembershipPackagesQueryDto>> Handle(
        ListMembershipPackagesQuery request, CancellationToken ct)
    {
        var q = ctx.MembershipPackages.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(searchTerm));
        }

        if (request.OnlyEnabled is not null)
            q = q.Where(x => x.IsEnabled == request.OnlyEnabled);

        // ThenBy(Id) makes the order stable (DurationDays is not unique), so paging never skips or repeats rows.
        var projectedQuery = q.OrderBy(x => x.DurationDays)
            .ThenBy(x => x.Id)
            .Select(x => new ListMembershipPackagesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                DurationDays = x.DurationDays,
                Price = x.Price,
                Description = x.Description,
                IsEnabled = x.IsEnabled
            });

        return await PageResult<ListMembershipPackagesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
