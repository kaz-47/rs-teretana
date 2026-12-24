namespace Market.Application.Modules.Memberships.MembershipPackages.Commands.Update;

public sealed class UpdateMembershipPackageCommandValidator : AbstractValidator<UpdateMembershipPackageCommand>
{
    public UpdateMembershipPackageCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        // Only the request itself is checked here (no database access, see ValidationBehavior).
        // The unique name needs the database, so it is checked by the handler (409).
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(MembershipPackageEntity.Constraints.NameMaxLength).WithMessage($"Naziv može imati najviše {MembershipPackageEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.DurationDays)
            .InclusiveBetween(MembershipPackageEntity.Constraints.DurationDaysMin, MembershipPackageEntity.Constraints.DurationDaysMax)
            .WithMessage($"Trajanje mora biti od {MembershipPackageEntity.Constraints.DurationDaysMin} do {MembershipPackageEntity.Constraints.DurationDaysMax} dana.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Cijena mora biti veća od 0.")
            .PrecisionScale(MembershipPackageEntity.Constraints.PricePrecision, MembershipPackageEntity.Constraints.PriceScale, ignoreTrailingZeros: true)
            .WithMessage($"Cijena može imati najviše {MembershipPackageEntity.Constraints.PriceScale} decimale.");

        RuleFor(x => x.Description)
            .MaximumLength(MembershipPackageEntity.Constraints.DescriptionMaxLength).WithMessage($"Opis može imati najviše {MembershipPackageEntity.Constraints.DescriptionMaxLength} znakova.");
    }
}
