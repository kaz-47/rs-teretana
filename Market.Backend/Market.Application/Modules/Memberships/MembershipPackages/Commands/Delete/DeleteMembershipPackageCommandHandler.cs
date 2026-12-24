namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Delete;

public class DeleteMembershipPackageCommandHandler(IAppDbContext ctx, IAppCurrentUser appCurrentUser)
    : IRequestHandler<DeleteMembershipPackageCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMembershipPackageCommand request, CancellationToken ct)
    {
        // Defense in depth: the endpoint is already protected by the "Admin" policy.
        if (!appCurrentUser.IsAdmin)
            throw new MarketForbiddenException("Samo vlasnik može brisati pakete.");

        var package = await ctx.MembershipPackages
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (package is null)
            throw new MarketNotFoundException($"Paket (ID={request.Id}) nije pronađen.");

        // Soft delete: DatabaseContext turns this into IsDeleted = true.
        ctx.MembershipPackages.Remove(package);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
