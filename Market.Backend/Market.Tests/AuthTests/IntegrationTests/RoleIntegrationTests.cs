using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AuthTests.IntegrationTests;

/// <summary>
/// Who may call what: the owner (admin) everything, the receptionist (employee) only the
/// endpoints with the Staff policy, a visitor without a token nothing.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class RoleIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public RoleIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> CreateReceptionistClientAsync() =>
        _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

    [Fact]
    public async Task StaffEndpoints_OwnerAndReceptionist_Return200()
    {
        // Arrange
        var owner = await _factory.GetAuthenticatedClientAsync();
        var receptionist = await CreateReceptionistClientAsync();

        // Act
        var ownerProducts = await owner.GetAsync("/Products");
        var receptionistProducts = await receptionist.GetAsync("/Products");
        var receptionistCategories = await receptionist.GetAsync("/ProductCategories");

        // Assert
        Assert.Equal(HttpStatusCode.OK, ownerProducts.StatusCode);
        Assert.Equal(HttpStatusCode.OK, receptionistProducts.StatusCode);
        Assert.Equal(HttpStatusCode.OK, receptionistCategories.StatusCode);
    }

    [Fact]
    public async Task OwnerEndpoints_Receptionist_Return403()
    {
        // Arrange
        var receptionist = await CreateReceptionistClientAsync();

        // Act
        var createCategory = await receptionist.PostAsJsonAsync("/ProductCategories", new { Name = "Not allowed" });
        var deleteProduct = await receptionist.DeleteAsync("/Products/1");
        var exchangeRates = await receptionist.GetAsync("/Currencies/rates");

        // Assert: logged in, but without the required role
        Assert.Equal(HttpStatusCode.Forbidden, createCategory.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleteProduct.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, exchangeRates.StatusCode);
    }

    [Fact]
    public async Task StaffEndpoints_Anonymous_Return401()
    {
        // Arrange
        var anonymous = _factory.CreateClient();

        // Act
        var products = await anonymous.GetAsync("/Products");
        var categories = await anonymous.GetAsync("/ProductCategories");

        // Assert: not logged in at all
        Assert.Equal(HttpStatusCode.Unauthorized, products.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, categories.StatusCode);
    }
}
