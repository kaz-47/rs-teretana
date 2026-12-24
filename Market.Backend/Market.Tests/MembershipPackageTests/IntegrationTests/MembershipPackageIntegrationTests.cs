using System.Net;
using System.Net.Http.Json;
using Market.Application.Common;
using Market.Application.Modules.Memberships.MembershipPackages.Queries.List;

namespace Market.Tests.MembershipPackageTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class MembershipPackageIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public MembershipPackageIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> CreateReceptionistClientAsync() =>
        _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

    private static object Package(string name, int durationDays = 30) =>
        new { Name = name, DurationDays = durationDays, Price = 50.00m, IsEnabled = true };

    private static async Task<int> CreateAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/MembershipPackages", Package(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    [Fact]
    public async Task Owner_CanCreateUpdateAndDelete()
    {
        // Arrange
        var owner = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateAsync(owner, "Crud package");

        // Act
        var update = await owner.PutAsJsonAsync($"/MembershipPackages/{id}", Package("Crud package 2", 60));
        var delete = await owner.DeleteAsync($"/MembershipPackages/{id}");
        var afterDelete = await owner.GetAsync($"/MembershipPackages/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task DuplicateName_Returns409_AndInvalidDuration_Returns400()
    {
        // Arrange
        var owner = await _factory.GetAuthenticatedClientAsync();
        await CreateAsync(owner, "Duplicate package");

        // Act
        var duplicate = await owner.PostAsJsonAsync("/MembershipPackages", Package("duplicate PACKAGE"));
        var invalid = await owner.PostAsJsonAsync("/MembershipPackages", Package("Invalid package", 367));

        // Assert: 409 is a conflict with existing data, 400 is a wrong input
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task Receptionist_CanReadButNotChange()
    {
        // Arrange
        var receptionist = await CreateReceptionistClientAsync();

        // Act
        var list = await receptionist.GetAsync("/MembershipPackages");
        var create = await receptionist.PostAsJsonAsync("/MembershipPackages", Package("Not allowed"));
        var delete = await receptionist.DeleteAsync("/MembershipPackages/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task List_FiltersByStatusAndName()
    {
        // Arrange: the seeder adds one inactive package ("Ljetni paket")
        var owner = await _factory.GetAuthenticatedClientAsync();

        // Act
        var inactive = await owner.GetFromJsonAsync<PageResult<ListMembershipPackagesQueryDto>>(
            "/MembershipPackages?onlyEnabled=false");
        var byName = await owner.GetFromJsonAsync<PageResult<ListMembershipPackagesQueryDto>>(
            "/MembershipPackages?search=LJETNI");

        // Assert
        Assert.NotEmpty(inactive!.Items);
        Assert.All(inactive.Items, x => Assert.False(x.IsEnabled));
        Assert.Equal("Ljetni paket", Assert.Single(byName!.Items).Name);
    }
}
