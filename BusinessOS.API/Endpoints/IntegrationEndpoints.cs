using BusinessOS.API.Authorization;
using BusinessOS.Application.Common.Authorization;
using BusinessOS.Application.Features.Integrations;

namespace BusinessOS.API.Endpoints;

public static class IntegrationEndpoints
{
    public static void MapIntegrationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/integrations").WithTags("Integrations").RequireAuthorization().RequireRateLimiting("api");
        group.MapGet("/marketplace", async (IIntegrationPlatform platform, CancellationToken ct) => Results.Ok(await platform.GetMarketplaceAsync(ct)));
        group.MapGet("/connections", async (IIntegrationPlatform platform, CancellationToken ct) => Results.Ok(await platform.GetConnectionsAsync(ct)));

        // Health is derived from the integration connection and activity records that are
        // currently persisted. Dead-letter and rate-limit telemetry is not implemented yet;
        // the response explicitly marks those metrics unavailable instead of presenting
        // fabricated zeroes as verified health.
        group.MapGet("/health", async (IIntegrationPlatform platform, CancellationToken ct) =>
        {
            var connections = await platform.GetConnectionsAsync(ct);
            var logs = await platform.GetLogsAsync(null, ct);
            var now = DateTime.UtcNow;
            var since = now.AddHours(-24);

            var items = IntegrationProviderCatalog.All.Select(provider =>
            {
                var connection = connections.FirstOrDefault(x =>
                    string.Equals(x.ProviderKey, provider.Key, StringComparison.OrdinalIgnoreCase));
                var providerLogs = logs.Where(x =>
                    string.Equals(x.ProviderKey, provider.Key, StringComparison.OrdinalIgnoreCase)).ToArray();
                var failures = providerLogs.Count(x => !x.Success && x.CreatedAt >= since);
                var expired = connection?.TokenExpiresAt is DateTime expiry && expiry <= now;
                var needsReconnect = expired || string.Equals(connection?.Status, "NeedsReauth", StringComparison.OrdinalIgnoreCase);
                var status = connection?.Status ?? "NotConnected";

                return new
                {
                    providerKey = provider.Key,
                    providerName = provider.Name,
                    category = provider.Category,
                    connectionStatus = status,
                    connectionId = connection?.Id,
                    lastSuccessfulSynchronization = connection?.LastSuccessAt,
                    tokenExpiresAt = connection?.TokenExpiresAt,
                    lastError = connection?.LastError,
                    credentialsExpired = expired,
                    needsReconnect,
                    openDeadLetters = (int?)null,
                    recentFailures = failures,
                    recentWebhookFailures = (int?)null,
                    recoveryInstructions = needsReconnect
                        ? "Reconnect this provider and verify its permissions."
                        : connection is null
                            ? "Connect this provider if your company needs it."
                            : failures > 0
                                ? "Review the recent activity log and test the connection."
                                : "No recent failed API calls were found in the retained activity logs."
                };
            }).ToArray();

            return Results.Ok(new
            {
                connectedCount = items.Count(x => string.Equals(x.connectionStatus, "Connected", StringComparison.OrdinalIgnoreCase)),
                disconnectedCount = items.Count(x => x.connectionId is null || !string.Equals(x.connectionStatus, "Connected", StringComparison.OrdinalIgnoreCase)),
                needsReauthCount = items.Count(x => x.needsReconnect),
                expiredCredentialCount = items.Count(x => x.credentialsExpired),
                openDeadLetterCount = (int?)null,
                recentApiErrorCount = items.Sum(x => x.recentFailures),
                rateLimitWarningCount = (int?)null,
                deadLetterTelemetryAvailable = false,
                webhookFailureTelemetryAvailable = false,
                rateLimitTelemetryAvailable = false,
                items,
                pendingReconnectActions = items.Where(x => x.needsReconnect)
                    .Select(x => x.providerName + " requires reconnection.")
                    .ToArray()
            });
        });
        group.MapPost("/{provider}/authorize", async (string provider, IntegrationAuthorizeRequest request, IIntegrationPlatform platform, CancellationToken ct) =>
            Results.Ok(await platform.BeginAuthorizeAsync(provider, request, ct))).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/{provider}/callback", async (string provider, IntegrationCallbackRequest request, IIntegrationPlatform platform, CancellationToken ct) =>
            Results.Ok(await platform.CompleteAuthorizeAsync(provider, request, ct))).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/connections/{id:guid}/disconnect", async (Guid id, IIntegrationPlatform platform, CancellationToken ct) =>
            Results.Ok(await platform.DisconnectAsync(id, ct))).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/connections/{id:guid}/test", async (Guid id, IIntegrationPlatform platform, CancellationToken ct) =>
            Results.Ok(await platform.TestAsync(id, ct))).RequirePermission(PermissionCodes.NalvaManage);
        group.MapGet("/logs", async (Guid? connectionId, IIntegrationPlatform platform, CancellationToken ct) =>
            Results.Ok(await platform.GetLogsAsync(connectionId, ct)));
        group.MapPost("/webhooks/{provider}/{connectionId:guid}", async (string provider, Guid connectionId, HttpRequest request, IIntegrationPlatform platform, CancellationToken ct) =>
        {
            using var reader = new StreamReader(request.Body);
            var body = await reader.ReadToEndAsync(ct);
            var signature = request.Headers["X-Hub-Signature-256"].FirstOrDefault()
                ?? request.Headers["Stripe-Signature"].FirstOrDefault()
                ?? request.Headers["X-Shopify-Hmac-Sha256"].FirstOrDefault()
                ?? request.Headers["X-CompanyOS-Signature"].FirstOrDefault();
            var eventId = request.Headers["X-GitHub-Delivery"].FirstOrDefault()
                ?? request.Headers["X-Event-Id"].FirstOrDefault();
            var result = await platform.ReceiveWebhookAsync(provider, connectionId, body, signature, eventId, ct);
            return Results.Json(new { message = result.Message }, statusCode: result.StatusCode);
        }).AllowAnonymous();
    }
}
