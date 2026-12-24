using Market.Application.Common.Exceptions;
using Market.Application.Modules.Memberships.MembershipPackages.Commands.Create;
using Market.Application.Modules.Memberships.MembershipPackages.Commands.Update;

namespace Market.Tests.MembershipPackageTests.UnitTests;

public class MembershipPackageUnitTests
{
    private static DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        return new DatabaseContext(options, new Microsoft.Extensions.Time.Testing.FakeTimeProvider());
    }

    private static CreateMembershipPackageCommand CreateCommand(string name = "Monthly", int durationDays = 30, decimal price = 50m) =>
        new() { Name = name, DurationDays = durationDays, Price = price };

    [Fact]
    public async Task Create_ValidPackage_IsSavedWithTrimmedName()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var handler = new CreateMembershipPackageCommandHandler(context);

        // Act
        var id = await handler.Handle(CreateCommand("  Monthly  "), CancellationToken.None);

        // Assert
        var package = await context.MembershipPackages.FindAsync(id);
        Assert.NotNull(package);
        Assert.Equal("Monthly", package.Name);
        Assert.Equal(30, package.DurationDays);
        Assert.Equal(50m, package.Price);
        Assert.True(package.IsEnabled);
    }

    [Fact]
    public async Task Create_DuplicateName_ThrowsConflict()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var handler = new CreateMembershipPackageCommandHandler(context);
        await handler.Handle(CreateCommand("Monthly"), CancellationToken.None);

        // Act + Assert: the check ignores upper and lower case
        await Assert.ThrowsAsync<MarketConflictException>(
            () => handler.Handle(CreateCommand("MONTHLY"), CancellationToken.None));
    }

    [Fact]
    public async Task Update_SameName_IsAllowed()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var id = await new CreateMembershipPackageCommandHandler(context)
            .Handle(CreateCommand("Monthly"), CancellationToken.None);
        var command = new UpdateMembershipPackageCommand
        {
            Id = id,
            Name = "Monthly",
            DurationDays = 30,
            Price = 55m,
            IsEnabled = false
        };

        // Act: the package is not a duplicate of itself
        await new UpdateMembershipPackageCommandHandler(context).Handle(command, CancellationToken.None);

        // Assert
        var package = await context.MembershipPackages.FindAsync(id);
        Assert.Equal(55m, package!.Price);
        Assert.False(package.IsEnabled);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(366, true)]
    [InlineData(0, false)]
    [InlineData(367, false)]
    public void Validator_DurationDays_MustBeFrom1To366(int durationDays, bool expected)
    {
        var result = new CreateMembershipPackageCommandValidator().Validate(CreateCommand(durationDays: durationDays));

        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData("0.01", true)]
    [InlineData("49.90", true)]
    [InlineData("0", false)]
    [InlineData("-5", false)]
    [InlineData("49.999", false)]
    public void Validator_Price_MustBePositiveWithTwoDecimals(string price, bool expected)
    {
        // decimal is not allowed in InlineData, so the price is given as text
        var value = decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture);

        var result = new CreateMembershipPackageCommandValidator().Validate(CreateCommand(price: value));

        Assert.Equal(expected, result.IsValid);
    }
}
