using Dsr.Architecture.Domain.Entities;
using System.Net;
using System.Net.Http.Json;
using UserPermission.Domain.Entities;

namespace UserPermission.IntegrationTests;

[TestFixture]
public class PermissionsIntegrationTests : IntegrationTestBase
{
    [Test]
    public async Task GetPermissions_ReturnsOkResult()
    {
        // Act
        var response = await _client.GetAsync("/Permissions/Get");
        var permissions = await response.Content.ReadFromJsonAsync<Result<List<Permission>>>();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(permissions?.ResultCode, Is.EqualTo(0));
        });

    }

    [Test]
    public async Task RequestPermission_ReturnsCreatedResult()
    {
        // Arrange
        var permission = new Permission("John", "Doe", 1, DateTime.Now);

        // Act
        var response = await _client.PostAsJsonAsync("/Permissions/Request", permission);
        var result = await response.Content.ReadFromJsonAsync<ResultSimple>();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(result?.ResultCode, Is.EqualTo(0));
        });
    }

    [Test]
    public async Task ModifyPermission_ReturnsCreatedResult()
    {
        // Arrange
        var responseGet = await _client.GetAsync("/Permissions/Get");
        var permissions = await responseGet.Content.ReadFromJsonAsync<Result<List<Permission>>>();

        var modifiedPermission = permissions?.Content?.FirstOrDefault();

        if (modifiedPermission != null)
        {
            modifiedPermission.EmployeeForename += "Test"; 

            // Act
            var response = await _client.PutAsJsonAsync("/Permissions/Modify", modifiedPermission);
            var result = await response.Content.ReadFromJsonAsync<ResultSimple>();


            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(result?.ResultCode, Is.EqualTo(0));
            });
        }
    }
}
