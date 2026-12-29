using Microsoft.AspNetCore.Mvc.Testing;

namespace ToolsApi.Tests;

public class HealthTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_returns_OK()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.EnsureSuccessStatusCode();
        Assert.Equal("OK", await response.Content.ReadAsStringAsync());
    }
}
