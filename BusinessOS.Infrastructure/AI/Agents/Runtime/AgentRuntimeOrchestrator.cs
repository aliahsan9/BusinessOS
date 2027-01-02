using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Agents.DTOs;
using BusinessOS.Application.Features.Agents;
using BusinessOS.Application.Features.Agents.Enums;
using BusinessOS.Application.Features.Agents.Services;
using BusinessOS.Application.Features.AI.DTOs;
using BusinessOS.Application.Features.AI.Enums;
using BusinessOS.Application.Features.AI.Services;
using BusinessOS.Domain.Enums;
using BusinessOS.Infrastructure.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessOS.Infrastructure.AI.Agents.Runtime;

public sealed class AgentRuntimeOrchestrator : IAgentRuntimeOrchestrator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IAgentIntentParser _intentParser;
    private readonly IAgentPlanner _planner;
    private readonly IAgentWorkflowService _workflows;
    private readonly IAgentToolExecutor _executor;
    private readonly IAiCopilotOrchestrator _copilot;
    private readonly IAiContextService _contextService;
    private readonly IAiMemoryService _memory;
    private readonly IAiPermissionValidator _permissions;
    private readonly IAiInsightService _insights;
    private readonly ICurrentUserService _currentUser;
    private readonly ISaleOrderDraftService _saleDrafts;
    private readonly SophiaModelToolLoop _modelLoop;
    private readonly IAgentActionLogger _actionLogger;
    private readonly IApplicationDbContext _db;
    private readonly ILogger<AgentRuntimeOrchestrator> _logger;

    public AgentRuntimeOrchestrator(
        IAgentIntentParser intentParser,
        IAgentPlanner planner,
        IAgentWorkflowService workflows,
        IAgentToolExecutor executor,
        IAiCopilotOrchestrator copilot,
        IAiContextService contextService,
        IAiMemoryService memory,
        IAiPermissionValidator permissions,
        IAiInsightService insights,
        ICurrentUserService currentUser,
        ISaleOrderDraftService saleDrafts,
        SophiaModelToolLoop modelLoop,
        IAgentActionLogger actionLogger,
        IApplicationDbContext db,
        ILogger<AgentRuntimeOrchestrator> logger)
    {
        _intentParser = intentParser;
        _planner = planner;
        _workflows = workflows;
        _executor = executor;
        _copilot = copilot;
        _contextService = contextService;
        _memory = memory;
        _permissions = permissions;
        _insights = insights;
        _currentUser = currentUser;
        _saleDrafts = saleDrafts;
        _modelLoop = modelLoop;
        _actionLogger = actionLogger;
        _db = db;
        _logger = logger;
    }

    public async IAsyncEnumerable<AgentStreamChunkDto> RunStreamAsync(
        AgentChatRequest request,
        string agentKey,
        string language,
        AgentPersonaDto persona,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        yield return Status("Thinking…");

        var chatRequest = new AiChatRequest(
            request.Message,
            request.CurrentPage,
            request.SearchQuery,
            request.CustomerId,
            request.OrderId,
            request.InvoiceId,
            request.ProjectId);

        var page = _contextService.BuildPageContext(chatRequest);
        var sessionId = await _memory.GetOrCreateSessionAsync(
            chatRequest,
            request.SessionId ?? request.ConversationId,
            cancellationToken);
        var memory = await _memory.LoadAsync(sessionId, cancellationToken);
        language = ConversationLanguage.ResolveTurn(
            request.Message,
            request.Language,
            memory.PreferredLanguage,
            language);

        yield return Status("Planning…");

        var intent = _intentParser.Parse(request.Message, page, memory, language);
        var storedPending = AgentActionClarifier.Read(memory.PendingActionJson);
        var abandonPending = false;
        var pending = storedPending;
        if (pending is not null
            && ((pending.UserId is not null && pending.UserId != _currentUser.UserId)
                || (pending.TenantId is Guid pendingTenant
                    && _currentUser.TenantId is Guid currentTenant
                    && pendingTenant != currentTenant)))
        {
            pending = null;
            abandonPending = true;
        }
        if (pending is not null && AgentPendingAction.IsExpired(pending, DateTime.UtcNow))
        {
            var expiredTool = pending.Tool;
            await _memory.SetPendingActionAsync(sessionId, null, cancellationToken);
            if (AgentActionClarifier.IsCancel(request.Message))
            {
                var alreadyDropped = "That request had already expired, so nothing will be created or changed.";
                var droppedResponse = BuildResponse(persona, agentKey, language, AiCopilotIntent.Conversational, sessionId, alreadyDropped);
                await foreach (var chunk in StreamText(alreadyDropped, droppedResponse, cancellationToken))
                    yield return chunk;
                yield break;
            }

            var continuing = !AgentActionClarifier.ShouldReleaseDraft(request.Message)
                && !AgentActionClarifier.IsDifferentCommand(request.Message, expiredTool);
            pending = null;
            if (continuing)
            {
                var expired = "That request sat for a while, so I dropped it. Tell me again if you still want to do it.";
                var expiredResponse = BuildResponse(persona, agentKey, language, AiCopilotIntent.Conversational, sessionId, expired);
                await foreach (var chunk in StreamText(expired, expiredResponse, cancellationToken))
                    yield return chunk;
                yield break;
            }
        }

        if (pending is not null && AgentActionClarifier.IsCancel(request.Message))
        {
            await _memory.SetPendingActionAsync(sessionId, null, cancellationToken);
            var cancelled = "Okay, I cancelled that. I won't create or change anything. What do you want to do next?";
            var cancelledResponse = BuildResponse(persona, agentKey, language, AiCopilotIntent.Conversational, sessionId, cancelled);
            await foreach (var chunk in StreamText(cancelled, cancelledResponse, cancellationToken))
                yield return chunk;
            yield break;
        }

        if (pending is not null && (AgentActionClarifier.IsSmallTalk(request.Message)
            || AgentActionClarifier.ShouldReleaseDraft(request.Message)
            || AgentActionClarifier.IsDifferentCommand(request.Message, pending.Tool)))
        {
            pending = null;
            abandonPending = true;
        }
        else if (pending is not null)
        {
            intent = new AiIntentDetectionResult
            {
                Intent = AiCopilotIntent.ActionCreate,
                Confidence = 0.96,
                SuggestedTools = [pending.Tool]
            };
        }

        var permission = _permissions.ValidateIntent(intent.Intent, intent.SuggestedTools);
        if (!permission.Allowed)
        {
            var denied = BuildResponse(
                persona,
                agentKey,
                language,
                intent.Intent,
                sessionId,
                permission.DenialReason ?? "Permission denied.",
                permissionDenied: true);
            yield return new AgentStreamChunkDto { Type = "final", Content = denied.Reply, FinalResponse = denied };
            yield break;
        }

        // Conversational / help / dashboard / document search → existing copilot (preserves /api/ai parity).
        if (!ShouldUseEmployeeRuntime(intent))
        {
            if (abandonPending)
                await _memory.SetPendingActionAsync(sessionId, null, cancellationToken);

            if (!AiNaturalReplyBuilder.IsStandaloneSmallTalk(request.Message))
                yield return Status("Consulting business data…");
            var copilotRequest = new AiCopilotChatRequest(
                request.Message,
                request.CurrentPage,
                request.SearchQuery,
                request.CustomerId,
                request.OrderId,
                request.InvoiceId,
                request.ProjectId,
                sessionId,
                request.Stream,
                agentKey,
                language,
                PreferEmployeeTone: true,
                request.WorkflowId,
                sessionId,
                request.ClientRequestId);

            var copilotResponse = await _copilot.ProcessAsync(copilotRequest, cancellationToken);
            var mapped = MapCopilot(copilotResponse, persona, agentKey, language);
            foreach (var word in mapped.Reply.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                yield return new AgentStreamChunkDto { Type = "token", Content = word + " " };
                await Task.Delay(8, cancellationToken);
            }
            yield return new AgentStreamChunkDto { Type = "final", Content = mapped.Reply, FinalResponse = mapped };
            yield break;
        }

        if (_modelLoop.IsAvailable
            && intent.Intent is not (AiCopilotIntent.ActionCreate or AiCopilotIntent.Workflow or AiCopilotIntent.ReportGeneration or AiCopilotIntent.Onboarding)
            && !intent.SuggestedTools.Any(AiToolSafetyGate.IsMutating))
        {
            var modelTimer = Stopwatch.StartNew();
            var model = await _modelLoop.TryAnswerAsync(
                request.Message,
                language,
                page,
                memory,
                sessionId,
                cancellationToken,
                intent,
                agentKey);
            modelTimer.Stop();
            var needsData = intent.SuggestedTools.Count > 0;
            if (model is not null
                && (model.ProviderError
                    || (AiToolScope.StaysOnScope(intent, model.ToolsUsed) && (model.ToolCalls > 0 || !needsData))))
            {
                if (abandonPending)
                    await _memory.SetPendingActionAsync(sessionId, null, cancellationToken);

                await _memory.CompleteTurnAsync(
                    sessionId,
                    chatRequest,
                    intent.Intent,
                    request.Message,
                    model.Reply,
                    model.ToolsUsed,
                    citations: null,
                    clientRequestId: request.ClientRequestId,
                    cancellationToken: cancellationToken,
                    updatePendingAction: abandonPending,
                    pendingActionJson: null,
                    preferredLanguage: language);

                await _actionLogger.LogAsync(new AgentActionLogEntry
                {
                    Intent = intent.Intent,
                    ToolsUsed = model.ToolsUsed,
                    TokenUsage = model.TokenUsage,
                    ExecutionTimeMs = modelTimer.ElapsedMilliseconds,
                    Success = !model.ProviderError,
                    FailureReason = model.ProviderError ? model.Reply : null,
                    SessionId = sessionId
                }, cancellationToken);

                var modelResponse = BuildResponse(
                    persona,
                    agentKey,
                    language,
                    intent.Intent,
                    sessionId,
                    model.Reply,
                    toolsUsed: model.ToolsUsed);
                await foreach (var chunk in StreamText(model.Reply, modelResponse, cancellationToken))
                    yield return chunk;
                yield break;
            }
        }

        var state = new AgentExecutionState
        {
            CustomerId = request.CustomerId ?? page.CustomerId ?? memory.SelectedCustomerId,
            CustomerName = memory.SelectedCustomerName,
            OrderId = request.OrderId ?? page.OrderId ?? memory.SelectedOrderId,
            InvoiceId = request.InvoiceId ?? page.InvoiceId ?? memory.SelectedInvoiceId
        };

        AgentWorkflowDto? workflow = null;
        AgentWorkflowCheckpointDto? checkpoint = null;
        var toolsUsed = new List<string>();
        var suggestions = new List<AiSuggestionDto>();
        AiActionResultDto? lastAction = null;
        var summaries = new List<string>();
        string? clarification = null;
        AiPendingConfirmationDto? confirmationCard = null;
        var updatePending = abandonPending;
        string? pendingJson = null;
        var awaitingDetails = false;
        JsonElement? injectedArgs = null;
        AiToolName? injectedTool = null;
        string? confirmedPendingJson = null;

        var planMessage = string.IsNullOrWhiteSpace(pending?.OriginalRequest)
            ? request.Message
            : pending!.OriginalRequest!;

        var firstTool = pending?.Tool
            ?? (intent.SuggestedTools.Count > 0 ? intent.SuggestedTools[0] : (AiToolName?)null);
        if (firstTool is AiToolName briefTool && AgentActionClarifier.NeedsBrief(briefTool))
        {
            yield return Status("Checking the details…");
            var decision = await ClarifyAsync(briefTool, request.Message, pending, state, page, sessionId, cancellationToken);
            if (!decision.ShouldExecute)
            {
                await _memory.CompleteTurnAsync(
                    sessionId,
                    chatRequest,
                    intent.Intent,
                    request.Message,
                    decision.Question,
                    toolsUsed: null,
                    citations: null,
                    clientRequestId: request.ClientRequestId,
                    cancellationToken: cancellationToken,
                    updatePendingAction: true,
                    pendingActionJson: decision.PendingJson,
                    preferredLanguage: language);

                var held = BuildResponse(
                    persona,
                    agentKey,
                    language,
                    intent.Intent,
                    sessionId,
                    decision.Question,
                    suggestions: decision.Suggestions,
                    confirmation: decision.Confirmation);
                await foreach (var chunk in StreamText(decision.Question, held, cancellationToken))
                    yield return chunk;
                yield break;
            }

            injectedTool = briefTool;
            injectedArgs = decision.Args;
            confirmedPendingJson = decision.PendingJson;
            updatePending = true;
            pendingJson = null;
        }

        var useWorkflow = _planner.RequiresWorkflow(intent.Intent, planMessage, memory)
            || LooksLikeMultiStep(planMessage);

        IReadOnlyList<(string StepKey, string Title, AiToolName? Tool)> steps;
        if (useWorkflow)
        {
            var plan = _planner.Plan(agentKey, intent.Intent, planMessage, page, memory);
            var userId = _currentUser.UserId
                ?? throw new InvalidOperationException("User context is required.");
            workflow = await _workflows.CreateFromPlanAsync(plan, userId, sessionId, cancellationToken);
            checkpoint = new AgentWorkflowCheckpointDto
            {
                OriginalRequest = planMessage,
                AgentKey = agentKey,
                Language = language,
                Intent = intent.Intent,
                SessionId = sessionId,
                Request = new AgentChatRequest\n                {\n                    Message = planMessage,\n                    AgentKey = request.AgentKey,\n                    Language = language,\n                    CurrentPage = request.CurrentPage,\n                    SearchQuery = request.SearchQuery,\n                    CustomerId = state.CustomerId,\n                    OrderId = state.OrderId,\n                    InvoiceId = state.InvoiceId,\n                    ProjectId = request.ProjectId,\n                    SessionId = sessionId,\n                    ConversationId = sessionId,\n                    ClientRequestId = request.ClientRequestId,\n                    PreferEmployeeTone = request.PreferEmployeeTone,\n                    Stream = request.Stream\n                },
                Page = page,
                Plan = plan,
                ExecutionState = state
            };
            await _workflows.InitializeCheckpointAsync(workflow.Id, checkpoint, cancellationToken);
            workflow = await _workflows.StartAsync(workflow.Id, cancellationToken);

            yield return new AgentStreamChunkDto
            {
                Type = "status",
                Content = "Executing workflow…",
                WorkflowId = workflow.Id
            };

            steps = plan.Steps
                .OrderBy(s => s.SortOrder)
                .Select(s => (s.StepKey, s.Title, s.ToolName))
                .ToList();
        }
        else
        {
            var primary = intent.SuggestedTools.FirstOrDefault();
            if (primary == default && intent.SuggestedTools.Count == 0)
            {
                // Fall back to copilot if we somehow got here without tools.
                if (abandonPending)
                    await _memory.SetPendingActionAsync(sessionId, null, cancellationToken);

                var copilotResponse = await _copilot.ProcessAsync(
                    new AiCopilotChatRequest(
                        request.Message, request.CurrentPage, request.SearchQuery,
                        request.CustomerId, request.OrderId, request.InvoiceId, request.ProjectId,
                        sessionId, false, agentKey, language, true, null, sessionId, request.ClientRequestId),
                    cancellationToken);
                var mapped = MapCopilot(copilotResponse, persona, agentKey, language);
                yield return new AgentStreamChunkDto { Type = "final", Content = mapped.Reply, FinalResponse = mapped };
                yield break;
            }

            steps =
            [
                ("execute", DescribeTool(primary), primary)
            ];
        }

        var toolExecutions = 0;
        foreach (var (stepKey, title, toolName) in steps)
        {
            if (toolName is not null && ++toolExecutions > 8)
            {
                clarification = "I can only run a limited number of actions in one request.";
                break;
            }

            if (toolName is null)
            {
                if (workflow is not null)
                {
                    var skipped = await _workflows.SkipStepAsync(workflow.Id, stepKey, "Summary step", cancellationToken);
                    yield return new AgentStreamChunkDto
                    {
                        Type = "workflow_step",
                        Content = title,
                        WorkflowId = workflow.Id,
                        WorkflowStep = skipped
                    };
                }
                continue;
            }

            if (AgentActionClarifier.NeedsBrief(toolName.Value) && toolName != injectedTool)
            {
                var decision = await ClarifyAsync(toolName.Value, request.Message, pending: null, state, page, sessionId, cancellationToken);
                if (!decision.ShouldExecute)
                {
                    awaitingDetails = true;
                    updatePending = true;
                    pendingJson = decision.PendingJson;
                    confirmationCard = decision.Confirmation;
                    suggestions.AddRange(decision.Suggestions);
                    var prefix = summaries.Count > 0 ? string.Join("\n", summaries) + "\n\n" : "";
                    clarification = prefix + decision.Question;
                    break;
                }

                injectedTool = toolName;
                injectedArgs = decision.Args;
                confirmedPendingJson = decision.PendingJson;
            }

            yield return Status(title);

            if (workflow is not null)
            {
                checkpoint = checkpoint! with { State = "Executing", CurrentStepKey = stepKey, ExecutionState = state, UpdatedAt = DateTime.UtcNow };
                await _workflows.UpdateCheckpointAsync(workflow.Id, checkpoint, cancellationToken);
                var began = await _workflows.BeginStepAsync(workflow.Id, stepKey, title, cancellationToken);
                yield return new AgentStreamChunkDto
                {
                    Type = "workflow_step",
                    Content = title,
                    WorkflowId = workflow.Id,
                    WorkflowStep = began
                };
            }

            yield return new AgentStreamChunkDto
            {
                Type = "tool",
                Content = $"Calling {toolName}…",
                ToolName = toolName.ToString(),
                WorkflowId = workflow?.Id
            };

            yield return Status("Validating…");
            yield return Status("Executing…");

            AgentToolExecutionResult? exec = null;
            Exception? stepError = null;
            try
            {
                exec = await _executor.ExecuteAsync(new AgentToolExecutionRequest
                {
                    AgentKey = agentKey,
                    ToolName = toolName.Value,
                    Message = injectedTool == toolName && pending?.OriginalRequest is { Length: > 0 } originalRequest
                        ? originalRequest
                        : request.Message,
                    Language = language,
                    Intent = intent.Intent,
                    Page = page,
                    Memory = memory,
                    SessionId = sessionId,
                    State = state,
                    WorkflowId = workflow?.Id,
                    StepKey = stepKey,
                    StepTitle = title,
                    PreextractedArgs = toolName == injectedTool ? injectedArgs : null
                }, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Keep the durable Running marker. Recovery must reconcile this boundary
                // rather than replay a possibly committed external side effect.
                throw;
            }
            catch (Exception ex)
            {
                stepError = ex;
                _logger.LogError(ex, "Tool step {Step} failed hard", stepKey);
            }

            if (stepError is not null)
            {
                if (workflow is not null)
                {
                    var uncertain = AiToolSafetyGate.IsMutating(toolName.Value);
                    checkpoint = checkpoint! with
                    {
                        State = uncertain ? "ReconciliationRequired" : "Ready",
                        CurrentStepKey = uncertain ? stepKey : null,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _workflows.UpdateCheckpointAsync(workflow.Id, checkpoint, cancellationToken);
                    await _workflows.FailStepAsync(workflow.Id, stepKey, stepError.Message, cancellationToken);
                }
                clarification = stepError.Message;
                break;
            }

            if (exec is null)
            {
                clarification = "Tool execution returned no result.";
                break;
            }

            state = exec.State;
            toolsUsed.Add(exec.ToolResult.ToolName);
            if (exec.ToolResult.ActionResult is not null)
                lastAction = exec.ToolResult.ActionResult;
            if (!string.IsNullOrWhiteSpace(exec.ToolResult.Summary))
                summaries.Add(exec.ToolResult.Summary);

            yield return new AgentStreamChunkDto
            {
                Type = "tool",
                Content = exec.ToolResult.Summary,
                ToolName = exec.ToolResult.ToolName,
                WorkflowId = workflow?.Id
            };

            if (exec.PermissionDenied || exec.Correction?.FailureKind == AgentFailureKind.PermissionDenied)
            {
                clarification = exec.DenialReason ?? exec.Correction?.ClarificationMessage;
                if (workflow is not null)
                {
                    checkpoint = checkpoint! with { State = "Ready", CurrentStepKey = null, UpdatedAt = DateTime.UtcNow };
                    await _workflows.UpdateCheckpointAsync(workflow.Id, checkpoint, cancellationToken);
                    await _workflows.FailStepAsync(workflow.Id, stepKey, clarification ?? "Permission denied", cancellationToken);
                }
                break;
            }

            if (!exec.ToolResult.Success)
            {
                if (confirmedPendingJson is not null)
                {
                    updatePending = true;
                    pendingJson = confirmedPendingJson;
                }

                if (exec.Correction?.Suggestions.Count > 0)
                    suggestions.AddRange(exec.Correction.Suggestions);

                clarification = exec.Correction?.ClarificationMessage
                    ?? exec.Correction?.SuggestedFixMessage
                    ?? exec.ToolResult.Summary;

                if (workflow is not null)
                {
                    var uncertain = AiToolSafetyGate.IsMutating(toolName.Value);
                    checkpoint = checkpoint! with
                    {
                        State = uncertain ? "ReconciliationRequired" : "Ready",
                        CurrentStepKey = uncertain ? stepKey : null,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _workflows.UpdateCheckpointAsync(workflow.Id, checkpoint, cancellationToken);
                    await _workflows.FailStepAsync(workflow.Id, stepKey, clarification, cancellationToken);
                }

                // Stop multi-step on failure pending clarification.
                break;
            }

            yield return Status("Saving…");

            if (workflow is not null)
            {
                checkpoint = checkpoint! with
                {
                    State = "Ready",
                    CurrentStepKey = null,
                    ExecutionState = state,
                    UpdatedAt = DateTime.UtcNow
                };
                var completed = await _workflows.CompleteStepWithCheckpointAsync(
                    workflow.Id,
                    stepKey,
                    exec.ToolResult.Summary,
                    checkpoint,
                    cancellationToken);

                yield return new AgentStreamChunkDto
                {
                    Type = "workflow_step",
                    Content = exec.ToolResult.Summary,
                    WorkflowId = workflow.Id,
                    WorkflowStep = completed
                };
            }
        }

        if (workflow is not null)
        {
            if (awaitingDetails || clarification is null)
                await _workflows.CompleteAsync(workflow.Id, string.Join(" | ", summaries.Take(3)), cancellationToken);
            else
                await _workflows.FailAsync(workflow.Id, clarification, cancellationToken);

            workflow = await _workflows.GetAsync(workflow.Id, cancellationToken);
        }

        yield return Status(awaitingDetails ? "Need a few details…" : "Completed");

        var reply = BuildReply(summaries, clarification, language, lastAction);
        var spoken = BuildSpoken(reply, language, lastAction);

        if (!awaitingDetails)
        {
            try
            {
                var proactive = await _insights.GetProactiveInsightsAsync(cancellationToken);
                foreach (var insight in proactive.Where(i =>
                             i.Severity.Equals("high", StringComparison.OrdinalIgnoreCase)).Take(2))
                {
                    suggestions.Add(new AiSuggestionDto
                    {
                        Label = insight.Title,
                        Message = insight.Message
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Proactive insights skipped");
            }
        }

        await _memory.CompleteTurnAsync(
            sessionId,
            chatRequest,
            intent.Intent,
            request.Message,
            reply,
            toolsUsed,
            citations: null,
            clientRequestId: request.ClientRequestId,
            cancellationToken: cancellationToken,
            updatePendingAction: updatePending,
            pendingActionJson: pendingJson,
            preferredLanguage: language);

        var response = new AgentChatResponse
        {
            Reply = reply,
            SpokenReply = spoken,
            SessionId = sessionId,
            ConversationId = sessionId,
            AgentKey = agentKey,
            AgentDisplayName = persona.DisplayName,
            Intent = intent.Intent,
            WorkflowId = workflow?.Id,
            WorkflowSteps = workflow?.Steps ?? [],
            ToolsUsed = toolsUsed,
            Suggestions = suggestions,
            ActionResult = lastAction,
            PermissionDenied = clarification is not null && clarification.Contains("permission", StringComparison.OrdinalIgnoreCase),
            Language = language,
            TextDirection = AgentLanguages.IsRtl(language) ? "rtl" : "ltr",
            PendingConfirmation = confirmationCard
        };

        foreach (var word in reply.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            yield return new AgentStreamChunkDto { Type = "token", Content = word + " " };
            await Task.Delay(8, cancellationToken);
        }

        yield return new AgentStreamChunkDto
        {
            Type = "final",
            Content = reply,
            FinalResponse = response,
            WorkflowId = workflow?.Id
        };
    }

    private async Task<AgentClarificationDecision> ClarifyAsync(
        AiToolName tool,
        string message,
        AgentPendingAction? pending,
        AgentExecutionState state,
        AiPageContextDto page,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var decision = AgentActionClarifier.Decide(tool, message, pending, state, page);
        if (tool == AiToolName.CreateSale)
            decision = await _saleDrafts.ApplyAsync(decision, message, sessionId, cancellationToken);

        decision = await BlockDuplicateProductSkuAsync(decision, cancellationToken);
        var stamped = AgentActionClarifier.StampOwner(
            decision.PendingJson,
            _currentUser.UserId,
            _currentUser.TenantId);
        if (stamped == decision.PendingJson)
            return decision;

        return new AgentClarificationDecision
        {
            ShouldExecute = decision.ShouldExecute,
            Question = decision.Question,
            PendingJson = stamped,
            Args = decision.Args,
            Tool = decision.Tool,
            Suggestions = decision.Suggestions,
            Confirmation = decision.Confirmation
        };
    }

    private async Task<AgentClarificationDecision> BlockDuplicateProductSkuAsync(
        AgentClarificationDecision decision,
        CancellationToken cancellationToken)
    {
        if (decision.Tool != AiToolName.CreateProduct || string.IsNullOrWhiteSpace(decision.PendingJson))
            return decision;

        var pending = AgentActionClarifier.Read(decision.PendingJson);
        if (pending is null
            || !pending.Slots.TryGetValue("sku", out var sku)
            || string.IsNullOrWhiteSpace(sku))
        {
            return decision;
        }
        if (!pending.AwaitingConfirmation && !decision.ShouldExecute)
            return decision;

        var exists = await _db.Products.AsNoTracking()
            .AnyAsync(product => product.SKU == sku, cancellationToken);
        if (!exists)
            return decision;

        pending.Slots["sku"] = null;
        pending.AwaitingConfirmation = false;
        pending.NextField = "sku";
        pending.ConfirmationFingerprint = null;
        pending.UpdatedAtUtc = DateTime.UtcNow;
        return new AgentClarificationDecision
        {
            ShouldExecute = false,
            Tool = AiToolName.CreateProduct,
            Question = $"SKU {sku} is already used in this business. I did not create a product. What SKU should I use instead?",
            PendingJson = AgentActionClarifier.Write(pending),
            Suggestions = [new AiSuggestionDto { Label = "Cancel", Message = "Cancel" }]
        };
    }

    private static bool ShouldUseEmployeeRuntime(AiIntentDetectionResult intent)
    {
        if (intent.Intent is AiCopilotIntent.ActionCreate
            or AiCopilotIntent.ActionRead
            or AiCopilotIntent.ReportGeneration
            or AiCopilotIntent.Workflow
            or AiCopilotIntent.Recommendation)
        {
            return intent.SuggestedTools.Count > 0
                || intent.Intent is AiCopilotIntent.ReportGeneration or AiCopilotIntent.Workflow;
        }

        // Explicit employee write tools even if intent drifted.
        return intent.SuggestedTools.Any(IsEmployeeWriteTool);
    }

    private static bool IsEmployeeWriteTool(AiToolName tool) => tool is
        AiToolName.CreateCustomer or AiToolName.UpdateCustomer or AiToolName.DeleteCustomer
        or AiToolName.SearchCustomer or AiToolName.CreateProduct or AiToolName.UpdateProduct
        or AiToolName.DeleteProduct or AiToolName.SearchProduct or AiToolName.AdjustInventory
        or AiToolName.ReceiveStock or AiToolName.CreateSale or AiToolName.CreateInvoice
        or AiToolName.CancelInvoice or AiToolName.SearchInvoice or AiToolName.CreatePurchaseOrder
        or AiToolName.CreatePurchaseOrderDraft or AiToolName.ApprovePurchaseOrder
        or AiToolName.ReceivePurchase or AiToolName.CreateSupplier or AiToolName.UpdateSupplier
        or AiToolName.DeleteSupplier or AiToolName.SearchSupplier or AiToolName.ShowProfit
        or AiToolName.UpdateCompanyProfile or AiToolName.UpdateTaxDefaults
        or AiToolName.GenerateInventoryReport or AiToolName.GenerateSalesReport
        or AiToolName.GetInventorySummary or AiToolName.GetLowStock
        or AiToolName.GetPurchaseRecommendations;

    private static bool LooksLikeMultiStep(string message)
    {
        var text = message.ToLowerInvariant();
        return text.Contains(" then ")
            || text.Contains(" and then ")
            || text.Contains("after that")
            || (text.Contains("create customer") && text.Contains("invoice"))
            || (text.Contains("create customer") && text.Contains("sale"));
    }

    private static string DescribeTool(AiToolName tool) => tool switch
    {
        AiToolName.CreateCustomer => "Creating customer",
        AiToolName.UpdateCustomer => "Updating customer",
        AiToolName.DeleteCustomer => "Deleting customer",
        AiToolName.SearchCustomer => "Searching customers",
        AiToolName.CreateProduct => "Creating product",
        AiToolName.CreateSale => "Creating sale",
        AiToolName.CreateInvoice => "Creating invoice",
        AiToolName.AdjustInventory => "Adjusting inventory",
        AiToolName.ReceiveStock => "Receiving stock",
        AiToolName.CreatePurchaseOrder => "Creating purchase order",
        AiToolName.CreateSupplier => "Creating supplier",
        _ => $"Running {tool}"
    };

    private static string BuildReply(
        IReadOnlyList<string> summaries,
        string? clarification,
        string language,
        AiActionResultDto? action)
    {
        if (!string.IsNullOrWhiteSpace(clarification))
            return clarification;

        if (summaries.Count > 0)
            return string.Join("\n", summaries);

        if (action?.Success == true)
            return action.Message;

        return "Done.";
    }

    private static string BuildSpoken(string reply, string language, AiActionResultDto? action)
    {
        if (action is { Success: true } && !string.IsNullOrWhiteSpace(action.Message))
            return action.Message;
        // Prefer first line for TTS.
        var first = reply.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? reply;
        return first.Length > 280 ? first[..280] : first;
    }

    private static AgentChatResponse BuildResponse(
        AgentPersonaDto persona,
        string agentKey,
        string language,
        AiCopilotIntent intent,
        Guid sessionId,
        string reply,
        bool permissionDenied = false,
        IReadOnlyList<AiSuggestionDto>? suggestions = null,
        IReadOnlyList<string>? toolsUsed = null,
        AiPendingConfirmationDto? confirmation = null) =>
        new()
        {
            Reply = reply,
            SpokenReply = reply,
            SessionId = sessionId,
            ConversationId = sessionId,
            AgentKey = agentKey,
            AgentDisplayName = persona.DisplayName,
            Intent = intent,
            PermissionDenied = permissionDenied,
            Suggestions = suggestions ?? [],
            ToolsUsed = toolsUsed ?? [],
            Language = language,
            TextDirection = AgentLanguages.IsRtl(language) ? "rtl" : "ltr",
            PendingConfirmation = confirmation
        };

    private static async IAsyncEnumerable<AgentStreamChunkDto> StreamText(
        string reply,
        AgentChatResponse response,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (var word in reply.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            yield return new AgentStreamChunkDto { Type = "token", Content = word + " " };
            await Task.Delay(8, cancellationToken);
        }

        yield return new AgentStreamChunkDto
        {
            Type = "final",
            Content = reply,
            FinalResponse = response
        };
    }

    private static AgentChatResponse MapCopilot(
        AiCopilotChatResponse c,
        AgentPersonaDto persona,
        string agentKey,
        string language)
    {
        var reply = c.Reply ?? "";
        if (!string.IsNullOrWhiteSpace(persona.DisplayName))
        {
            reply = reply
                .Replace("BusinessOS AI Copilot", persona.DisplayName, StringComparison.OrdinalIgnoreCase)
                .Replace("BusinessOS AI", persona.DisplayName, StringComparison.OrdinalIgnoreCase);
        }

        return new AgentChatResponse
        {
            Reply = reply,
            SpokenReply = c.SpokenReply ?? reply,
            SessionId = c.SessionId,
            ConversationId = c.ConversationId ?? c.SessionId,
            AgentKey = c.AgentKey ?? agentKey,
            AgentDisplayName = persona.DisplayName,
            Intent = c.Intent,
            WorkflowId = c.WorkflowId,
            WorkflowSteps = c.WorkflowSteps.Select(s => new AgentWorkflowStepDto
            {
                Id = s.Id,
                StepKey = s.StepKey,
                Title = s.Title,
                Status = Enum.TryParse<AgentWorkflowStepStatus>(s.Status, true, out var st)
                    ? st
                    : AgentWorkflowStepStatus.Completed,
                SortOrder = s.SortOrder,
                Message = s.Message,
                StartedAt = s.StartedAt,
                CompletedAt = s.CompletedAt
            }).ToList(),
            ToolsUsed = c.ToolsUsed,
            Citations = c.Citations,
            Suggestions = c.Suggestions,
            QuickActions = c.QuickActions,
            SearchResults = c.SearchResults,
            Sources = c.Sources,
            ActionResult = c.ActionResult,
            PermissionDenied = c.PermissionDenied,
            Language = language,
            TextDirection = AgentLanguages.IsRtl(language) ? "rtl" : "ltr"
        };
    }

    private static AgentStreamChunkDto Status(string content) =>
        new() { Type = "status", Content = content };
}
