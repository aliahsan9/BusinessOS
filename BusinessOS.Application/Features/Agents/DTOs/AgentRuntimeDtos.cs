using System.Text.Json;
using BusinessOS.Application.Features.AI.DTOs;
using BusinessOS.Application.Features.AI.Enums;

namespace BusinessOS.Application.Features.Agents.DTOs;

/// <summary>
/// Mutable bag of entity IDs and values passed between workflow steps.
/// Serialized into <c>AgentWorkflowRun.ProgressJson</c>.
/// </summary>
public sealed class AgentExecutionState
{
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public Guid? ProductId { get; set; }
    public string? ProductName { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? InvoiceId { get; set; }
    public Guid? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public Guid? CategoryId { get; set; }
    public Dictionary<string, string?> Values { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public void Set(string key, string? value) => Values[key] = value;

    public string? Get(string key) =>
        Values.TryGetValue(key, out var v) ? v : null;
}

public enum AgentFailureKind
{
    None = 0,
    ValidationMissingFields = 1,
    DuplicateEntity = 2,
    NotFound = 3,
    PermissionDenied = 4,
    BusinessRule = 5,
    Transient = 6,
    Unknown = 7
}

public sealed class AgentSelfCorrectionResult
{
    public bool ShouldRetry { get; init; }
    public bool NeedsClarification { get; init; }
    public AgentFailureKind FailureKind { get; init; }
    public string? ClarificationMessage { get; init; }
    public string? SuggestedFixMessage { get; init; }
    public AiToolName? AlternateTool { get; init; }
    public JsonElement? RevisedArgs { get; init; }
    public IReadOnlyList<string> MissingFields { get; init; } = [];
    public IReadOnlyList<AiSuggestionDto> Suggestions { get; init; } = [];
}

public sealed class AgentToolExecutionRequest
{
    public string AgentKey { get; init; } = string.Empty;
    public AiToolName ToolName { get; init; }
    public string Message { get; init; } = default!;
    public string Language { get; init; } = "en";
    public AiCopilotIntent Intent { get; init; }
    public AiPageContextDto Page { get; init; } = new();
    public AiMemoryStateDto Memory { get; init; } = new();
    public Guid SessionId { get; init; }
    public AgentExecutionState State { get; init; } = new();
    public JsonElement? PreextractedArgs { get; init; }
    public string? StepKey { get; init; }
    public string? StepTitle { get; init; }
    public Guid? WorkflowId { get; init; }
}

public sealed class AgentToolExecutionResult
{
    public AiToolResult ToolResult { get; init; } = new() { ToolName = "Unknown", Summary = "" };
    public AgentExecutionState State { get; init; } = new();
    public AgentSelfCorrectionResult? Correction { get; init; }
    public bool PermissionDenied { get; init; }
    public string? DenialReason { get; init; }
    public long DurationMs { get; init; }
    public bool Retried { get; init; }
}

public sealed class AgentActionLogEntry
{
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public AiCopilotIntent Intent { get; init; }
    public string? ToolName { get; init; }

    /// <summary>
    /// Tools used when one entry covers several calls, such as an answer from the model loop.
    /// </summary>
    public IReadOnlyList<string>? ToolsUsed { get; init; }

    /// <summary>
    /// Total tokens, or null when the provider did not report usage.
    /// </summary>
    public int? TokenUsage { get; init; }

    public long ExecutionTimeMs { get; init; }
    public bool Success { get; init; }
    public string? FailureReason { get; init; }
    public Guid? SessionId { get; init; }
    public Guid? WorkflowId { get; init; }
    public string? StepKey { get; init; }
}


/// <summary>Versioned durable snapshot required to inspect or safely resume an interrupted workflow.</summary>
public sealed record AgentWorkflowCheckpointDto
{
    public int Version { get; init; } = 1;
    public string OriginalRequest { get; init; } = string.Empty;
    public string AgentKey { get; init; } = string.Empty;
    public string Language { get; init; } = "en";
    public AiCopilotIntent Intent { get; init; }
    public Guid SessionId { get; init; }
    public AgentChatRequest Request { get; init; } = new();
    public AiPageContextDto Page { get; init; } = new();
    public AgentWorkflowPlanDto Plan { get; init; } = new();
    public AgentExecutionState ExecutionState { get; init; } = new();
    public string State { get; init; } = "Ready";
    public string? CurrentStepKey { get; init; }
    public AgentWorkflowReconciliationDto? Reconciliation { get; init; }
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
}

/// <summary>Safe operator-facing recovery diagnostics; diagnostics never trigger execution.</summary>
public sealed class AgentWorkflowRecoveryDto
{
    public Guid WorkflowId { get; init; }
    public int? CheckpointVersion { get; init; }
    public string RecoveryState { get; init; } = "Unavailable";
    public bool CanResume { get; init; }
    public bool RequiresReconciliation { get; init; }
    public string? CurrentStepKey { get; init; }
    public DateTime? CheckpointUpdatedAt { get; init; }
    public IReadOnlyList<string> CompletedSteps { get; init; } = [];
    public IReadOnlyList<string> PendingSteps { get; init; } = [];
    public string Guidance { get; init; } = string.Empty;
    public AgentWorkflowReconciliationDto? LastReconciliation { get; init; }
}

/// <summary>
/// Records an operator's explicit verification of an interrupted step's external outcome.
/// A reconciliation never executes or retries the step.
/// </summary>
public sealed class AgentWorkflowReconciliationRequest
{
    public string StepKey { get; init; } = string.Empty;
    public bool SideEffectApplied { get; init; }
    public string OperatorNote { get; init; } = string.Empty;
}

/// <summary>Auditable operator attestation for an interrupted workflow step.</summary>
public sealed class AgentWorkflowReconciliationDto
{
    public string StepKey { get; init; } = string.Empty;
    public bool SideEffectApplied { get; init; }
    public string OperatorNote { get; init; } = string.Empty;
    public string OperatorUserId { get; init; } = string.Empty;
    public DateTime ReconciledAtUtc { get; init; }
}
