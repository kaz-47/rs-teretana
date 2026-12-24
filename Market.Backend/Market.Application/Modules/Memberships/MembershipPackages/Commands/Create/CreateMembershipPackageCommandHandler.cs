namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Create;

public class CreateMembershipPackageCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateMembershipPackageCommand, int>
{
    public async Task<int> Handle(CreateMembershipPackageCommand request, CancellationToken ct)
    {
        // Input format (required name, duration, price) is checked by CreateMembershipPackageCommandValidator.
        // The unique name needs the database, so it is checked here (409).
        // The unique index stays as the last guard for two simultaneous requests.
        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.MembershipPackages.AnyAsync(x => x.Name.ToLower() == normalized, ct))
        {
            throw new MarketConflictException("Paket sa ovim nazivom već postoji.");
        }

        var package = new MembershipPackageEntity
        {
            Name = name,
            DurationDays = request.DurationDays,
            Price = request.Price,
            Description = request.Description?.Trim(),
            IsEnabled = request.IsEnabled
        };

        ctx.MembershipPackages.Add(package);
        await ctx.SaveChangesAsync(ct);

        return package.Id;
    }
}
