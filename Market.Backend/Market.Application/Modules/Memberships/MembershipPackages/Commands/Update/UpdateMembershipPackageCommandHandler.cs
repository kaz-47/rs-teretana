namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Update;

public sealed class UpdateMembershipPackageCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateMembershipPackageCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMembershipPackageCommand request, CancellationToken ct)
    {
        var entity = await ctx.MembershipPackages
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Paket (ID={request.Id}) nije pronađen.");

        // The package itself is skipped, otherwise saving it without changing the name would return 409.
        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.MembershipPackages.AnyAsync(x => x.Id != request.Id && x.Name.ToLower() == normalized, ct))
            throw new MarketConflictException("Paket sa ovim nazivom već postoji.");

        entity.Name = name;
        entity.DurationDays = request.DurationDays;
        entity.Price = request.Price;
        entity.Description = request.Description?.Trim();
        entity.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
