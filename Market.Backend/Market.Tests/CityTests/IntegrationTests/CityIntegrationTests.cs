using System.Net;
using System.Net.Http.Json;
using Market.Application.Modules.Locations.Cities.Queries.List;

namespace Market.Tests.CityTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CityIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CityIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task List_Receptionist_ReturnsSeededCities()
    {
        // Arrange
        var receptionist = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        // Act
        var cities = await receptionist.GetFromJsonAsync<List<ListCitiesQueryDto>>("/Cities");

        // Assert
        Assert.Contains(cities!, x => x.Name == "Sarajevo" && x.PostalCode == "71000");
        Assert.Contains(cities!, x => x.Name == "Mostar" && x.PostalCode == "88000");
    }

    [Fact]
    public async Task List_Search_ReturnsOnlyMatchingCities()
    {
        // Arrange
        var owner = await _factory.GetAuthenticatedClientAsync();

        // Act: the search ignores upper and lower case
        var cities = await owner.GetFromJsonAsync<List<ListCitiesQueryDto>>("/Cities?search=ILIJ");

        // Assert
        Assert.Equal("Ilijaš", Assert.Single(cities!).Name);
    }

    [Fact]
    public async Task List_Anonymous_Returns401()
    {
        // Act
        var response = await _factory.CreateClient().GetAsync("/Cities");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
