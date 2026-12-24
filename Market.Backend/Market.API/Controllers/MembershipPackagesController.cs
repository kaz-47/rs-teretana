using Market.Application.Modules.Memberships.MembershipPackages.Commands.Create;
using Market.Application.Modules.Memberships.MembershipPackages.Commands.Delete;
using Market.Application.Modules.Memberships.MembershipPackages.Commands.Update;
using Market.Application.Modules.Memberships.MembershipPackages.Queries.GetById;
using Market.Application.Modules.Memberships.MembershipPackages.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MembershipPackagesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateMembershipPackageCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateMembershipPackageCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteMembershipPackageCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Staff)]
    public async Task<GetMembershipPackageByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetMembershipPackageByIdQuery { Id = id }, ct);
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Staff)]
    public async Task<PageResult<ListMembershipPackagesQueryDto>> List([FromQuery] ListMembershipPackagesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
