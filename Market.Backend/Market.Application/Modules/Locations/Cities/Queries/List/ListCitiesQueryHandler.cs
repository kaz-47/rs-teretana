namespace Market.Application.Modules.Locations.Cities.Queries.List;

public sealed class ListCitiesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListCitiesQuery, List<ListCitiesQueryDto>>
{
    public async Task<List<ListCitiesQueryDto>> Handle(ListCitiesQuery request, CancellationToken ct)
    {
        var q = ctx.Cities.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(searchTerm));
        }

        return await q
            .OrderBy(x => x.Name)
            .Select(x => new ListCitiesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                PostalCode = x.PostalCode
            })
            .ToListAsync(ct);
    }
}
