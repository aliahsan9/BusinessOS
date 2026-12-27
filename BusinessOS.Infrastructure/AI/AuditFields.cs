using System.Diagnostics;
using BusinessOS.Application.Features.Nalva;

namespace BusinessOS.Infrastructure.AI;

/// <summary>
/// Values shared by the AI audit rows and the agent workflow rows.
/// </summary>
internal static class AuditFields
{
    private const int MaxErrorLength = 2000;

    /// <summary>
    /// Trace identifier of the current request, or null when there is no W3C activity.
    /// </summary>
    public static string? CurrentTraceId() =>
        Activity.Current is { IdFormat: ActivityIdFormat.W3C } activity
            ? activity.TraceId.ToHexString()
            : null;

    /// <summary>
    /// Removes credentials from an error message and keeps it within the column length.
    /// OpenAiHttp runs first so that a bearer token is removed as a whole.
    /// </summary>
    public static string? SafeError(string? message)
    {
        if (message is null)
            return null;

        var redacted = NalvaGuard.Redact(OpenAiHttp.Redact(message));
        return redacted.Length <= MaxErrorLength ? redacted : redacted[..MaxErrorLength];
    }
}
