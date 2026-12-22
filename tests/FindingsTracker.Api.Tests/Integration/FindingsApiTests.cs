using System.Net;
using System.Net.Http.Json;
using System.Text;
using FindingsTracker.Api.Dtos;
using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Tests.Integration;

public class FindingsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static StringContent Json(string json) =>
        new(json, Encoding.UTF8, "application/json");

    private async Task<FindingResponse> CreateFindingAsync(string title = "Missing CSP header")
    {
        var response = await _client.PostAsJsonAsync("/api/findings",
            new { title, target = "https://example.com", severity = "High" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<FindingResponse>(TestJson.Options);
        Assert.NotNull(created);
        return created;
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithOpenFinding()
    {
        var response = await _client.PostAsJsonAsync("/api/findings",
            new { title = "Missing CSP header", target = "https://example.com", severity = "High" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<FindingResponse>(TestJson.Options);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Missing CSP header", created.Title);
        Assert.Equal(Severity.High, created.Severity);
        Assert.Equal(FindingStatus.Open, created.Status);
        Assert.EndsWith($"/api/findings/{created.Id}", response.Headers.Location?.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Create_ClientSendsIdAndStatus_IgnoresBothFields()
    {
        var response = await _client.PostAsJsonAsync("/api/findings", new
        {
            id = -1,
            title = "Mass assignment attempt",
            target = "https://example.com",
            severity = "Low",
            status = "Resolved"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<FindingResponse>(TestJson.Options);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(FindingStatus.Open, created.Status);
    }

    [Theory]
    [InlineData("""{ "title": "", "target": "https://example.com", "severity": "High" }""")]
    [InlineData("""{ "target": "https://example.com", "severity": "High" }""")]
    [InlineData("""{ "title": "x", "target": "", "severity": "High" }""")]
    [InlineData("""{ "title": "x", "target": "https://example.com", "severity": 99 }""")]
    [InlineData("""{ "title": "x", "target": "https://example.com", "severity": "Banana" }""")]
    public async Task Create_InvalidInput_Returns400(string json)
    {
        var response = await _client.PostAsync("/api/findings", Json(json));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_TitleLongerThan200Characters_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/findings",
            new { title = new string('a', 201), target = "https://example.com", severity = "High" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingFinding_Returns200WithFinding()
    {
        var created = await CreateFindingAsync("Weak TLS configuration");

        var response = await _client.GetAsync($"/api/findings/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var found = await response.Content.ReadFromJsonAsync<FindingResponse>(TestJson.Options);
        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Weak TLS configuration", found.Title);
    }

    [Fact]
    public async Task GetById_MissingFinding_Returns404()
    {
        var response = await _client.GetAsync($"/api/findings/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_AfterCreate_ContainsTheNewFinding()
    {
        var created = await CreateFindingAsync();

        var list = await _client.GetFromJsonAsync<List<FindingResponse>>("/api/findings", TestJson.Options);

        Assert.NotNull(list);
        Assert.Contains(list, f => f.Id == created.Id);
    }

    [Fact]
    public async Task UpdateStatus_ExistingFinding_Returns204AndPersistsChange()
    {
        var created = await CreateFindingAsync();

        var patch = await _client.PatchAsync($"/api/findings/{created.Id}/status",
            JsonContent.Create(new { status = "Resolved" }));

        Assert.Equal(HttpStatusCode.NoContent, patch.StatusCode);

        var found = await _client.GetFromJsonAsync<FindingResponse>($"/api/findings/{created.Id}", TestJson.Options);
        Assert.NotNull(found);
        Assert.Equal(FindingStatus.Resolved, found.Status);
    }

    [Fact]
    public async Task UpdateStatus_MissingFinding_Returns404()
    {
        var patch = await _client.PatchAsync($"/api/findings/{int.MaxValue}/status",
            JsonContent.Create(new { status = "Resolved" }));

        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
    }

    [Theory]
    [InlineData("""{ "status": "Banana" }""")]
    [InlineData("""{ "status": 99 }""")]
    public async Task UpdateStatus_InvalidStatus_Returns400(string json)
    {
        var created = await CreateFindingAsync();

        var patch = await _client.PatchAsync($"/api/findings/{created.Id}/status", Json(json));

        Assert.Equal(HttpStatusCode.BadRequest, patch.StatusCode);
    }
}
