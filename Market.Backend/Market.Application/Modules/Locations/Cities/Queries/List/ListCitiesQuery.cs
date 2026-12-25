namespace Market.Application.Modules.Locations.Cities.Queries.List;

/// <summary>
/// Cities for a dropdown (a short list, so it is not paged).
/// </summary>
public sealed class ListCitiesQuery : IRequest<List<ListCitiesQueryDto>>
{
    /// <summary>Search by city name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }
}
