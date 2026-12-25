using Market.Application.Modules.Locations.Cities.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Cities are reference data from the seeder, so there are no endpoints for changes.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CitiesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PolicyNames.Staff)]
    public async Task<List<ListCitiesQueryDto>> List([FromQuery] ListCitiesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
