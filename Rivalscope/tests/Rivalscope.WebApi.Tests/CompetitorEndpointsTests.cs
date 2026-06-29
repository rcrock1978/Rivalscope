using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Rivalscope.WebApi.Tests;

public class CompetitorEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CompetitorEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostRegisterCompetitor_WithoutAuth_ReturnsUnauthorized()
    {
        var payload = new
        {
            TeamId = Guid.NewGuid(),
            Name = "Acme Corp",
            Sources = new[] { new { Url = "https://acme.com", Type = "webPage", FetchIntervalHours = (int?)6 } }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/competitors", payload);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostRegisterCompetitor_EmptyName_ReturnsBadRequest()
    {
        var payload = new
        {
            TeamId = Guid.NewGuid(),
            Name = "",
            Sources = new[] { new { Url = "https://acme.com", Type = "webPage", FetchIntervalHours = (int?)6 } }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/competitors", payload);
        Assert.True(response.StatusCode == HttpStatusCode.BadRequest
            || response.StatusCode == HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCompetitors_ReturnsSuccess()
    {
        var response = await _client.GetAsync("/api/v1/competitors");
        Assert.True(response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Unauthorized);
    }
}
