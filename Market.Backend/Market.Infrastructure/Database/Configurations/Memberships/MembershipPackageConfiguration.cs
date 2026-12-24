namespace Market.Infrastructure.Database.Configurations.Memberships;

public class MembershipPackageConfiguration : IEntityTypeConfiguration<MembershipPackageEntity>
{
    public void Configure(EntityTypeBuilder<MembershipPackageEntity> builder)
    {
        builder
            .ToTable("MembershipPackages");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(MembershipPackageEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.DurationDays)
            .IsRequired();

        builder
            .Property(x => x.Price)
            .HasPrecision(MembershipPackageEntity.Constraints.PricePrecision, MembershipPackageEntity.Constraints.PriceScale);

        builder
            .Property(x => x.Description)
            .HasMaxLength(MembershipPackageEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        // Unique only among non-deleted packages: a soft-deleted package keeps its row,
        // and without the filter its name could never be used again.
        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
