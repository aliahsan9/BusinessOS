using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace BusinessOS.IntegrationTests;

[Collection("IntegrationTests")]
public sealed class MarketingIntegrationTests : IntegrationTestBase
{
    public MarketingIntegrationTests(BusinessOSWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Overview_RequiresAuthentication()
    {
        var response = await Client.GetAsync("/api/v1/marketing/overview");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Overview_ReturnsTenantScopedPersistedCounts()
    {
        var auth = await IntegrationHttp.RegisterAndAuthenticateAsync(Client);
        var create = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, "/api/v1/marketing/campaigns",
            auth, new { title = "Spring launch", objective = "Awareness", channel = "Social" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Get, "/api/v1/marketing/overview", auth);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        json.RootElement.GetProperty("campaigns").GetInt32().Should().Be(1);
        json.RootElement.GetProperty("activeCampaigns").GetInt32().Should().Be(0);
        json.RootElement.GetProperty("analyticsSnapshots").ValueKind.Should().Be(JsonValueKind.Null);
    }

    [Fact]
    public async Task CampaignId_FromAnotherTenant_IsNotFound()
    {
        var owner = await IntegrationHttp.RegisterAndAuthenticateAsync(Client);
        var otherTenant = await IntegrationHttp.RegisterAndAuthenticateAsync(Client);
        var create = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, "/api/v1/marketing/campaigns",
            owner, new { title = "Private campaign", objective = "Lead generation" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        using var body = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var id = body.RootElement.GetProperty("id").GetString();
        id.Should().NotBeNullOrWhiteSpace();

        var response = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Get, $"/api/v1/marketing/campaigns/{id}", otherTenant);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ContentMustBeApprovedBeforeScheduling()
    {
        var auth = await IntegrationHttp.RegisterAndAuthenticateAsync(Client);
        var create = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, "/api/v1/marketing/content",
            auth, new { title = "Draft post", body = "Draft copy", platform = "LinkedIn" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        using var body = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var id = body.RootElement.GetProperty("id").GetString();
        var schedule = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, $"/api/v1/marketing/content/{id}/schedule",
            auth, new { runAtUtc = DateTimeOffset.UtcNow.AddDays(1), idempotencyKey = "test-schedule-1" });
        schedule.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ContentApprovalWorkflow_AllowsSchedulingOnlyAfterApproval()
    {
        var auth = await IntegrationHttp.RegisterAndAuthenticateAsync(Client);
        var create = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, "/api/v1/marketing/content",
            auth, new { title = "Reviewed post", body = "Reviewed copy", platform = "LinkedIn" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        using var body = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var id = body.RootElement.GetProperty("id").GetString();

        var submit = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, $"/api/v1/marketing/content/{id}/submit", auth, new { unused = true });
        submit.StatusCode.Should().Be(HttpStatusCode.OK);

        var approve = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, $"/api/v1/marketing/content/{id}/approve", auth, new { });
        approve.StatusCode.Should().Be(HttpStatusCode.OK);

        var schedule = await IntegrationHttp.SendAuthorizedAsync(
            Client, HttpMethod.Post, $"/api/v1/marketing/content/{id}/schedule",
            auth, new { runAtUtc = DateTimeOffset.UtcNow.AddDays(1), idempotencyKey = "test-schedule-approved" });
        schedule.StatusCode.Should().Be(HttpStatusCode.OK);

        using var scheduled = JsonDocument.Parse(await schedule.Content.ReadAsStringAsync());
        scheduled.RootElement.GetProperty("publishingAvailable").GetBoolean().Should().BeFalse();
        scheduled.RootElement.GetProperty("status").GetString().Should().Be("Pending");
    }
}
