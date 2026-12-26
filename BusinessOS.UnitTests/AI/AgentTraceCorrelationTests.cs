using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Agents.DTOs;
using BusinessOS.Application.Features.Agents.Services;
using BusinessOS.Application.Features.AI.DTOs;
using BusinessOS.Application.Features.AI.Enums;
using BusinessOS.Application.Features.AI.Services;
using BusinessOS.Infrastructure.AI;
using BusinessOS.Infrastructure.AI.Agents;
using BusinessOS.Infrastructure.AI.Agents.Runtime;
using BusinessOS.Infrastructure.AI.Copilot;
using BusinessOS.Infrastructure.Data;
using BusinessOS.UnitTests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace BusinessOS.UnitTests.AI;

public class AgentTraceCorrelationTests
{
    private const string FakeKey = "sk-fake1234567890";

    [Fact]
    public async Task WorkflowAndItsToolCall_ShareTheTraceId_AndTheRowNamesTheStep()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        using var activity = StartRequest();
        var workflow = await CreateWorkflowAsync(context, tenantId);

        await ActionLogger(context, tenantId).LogAsync(new AgentActionLogEntry
        {
            Intent = AiCopilotIntent.Workflow,
            ToolName = "GetProducts",
            Success = true,
            WorkflowId = workflow.Id,
            StepKey = "read_inventory"
        });

        var run = await context.AgentWorkflowRuns.SingleAsync();
        var row = await context.AiCopilotAuditLogs.SingleAsync();
        run.TraceId.Should().Be(activity.TraceId.ToHexString());
        row.TraceId.Should().Be(run.TraceId);
        row.WorkflowRunId.Should().Be(run.Id);
        row.StepKey.Should().Be("read_inventory");
    }

    [Fact]
    public async Task WithoutAnActivity_TheTraceIdIsNull()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        Activity.Current = null;

        await CreateWorkflowAsync(context, tenantId);

        (await context.AgentWorkflowRuns.SingleAsync()).TraceId.Should().BeNull();
    }

    [Fact]
    public async Task TenantsThatSendTheSameTraceId_SeeOnlyTheirOwnRows()
    {
        var databaseName = Guid.NewGuid().ToString("N");
        var (contextA, tenantA, _) = TenantDatabase.Open(name: databaseName);
        var (contextB, tenantB, _) = TenantDatabase.Open(name: databaseName);
        await using var _ = contextA;
        await using var __ = contextB;
        using var activity = StartRequest();
        var traceId = activity.TraceId.ToHexString();

        foreach (var (context, tenant, tool) in new[]
                 {
                     (contextA, tenantA, "GetProducts"),
                     (contextB, tenantB, "GetInvoices")
                 })
        {
            await CreateWorkflowAsync(context, tenant);
            await ActionLogger(context, tenant).LogAsync(new AgentActionLogEntry { ToolName = tool, Success = true });
        }

        foreach (var (context, tenant, tool) in new[]
                 {
                     (contextA, tenantA, "GetProducts"),
                     (contextB, tenantB, "GetInvoices")
                 })
        {
            var rows = await context.AiCopilotAuditLogs.Where(l => l.TraceId == traceId).ToListAsync();
            rows.Should().ContainSingle().Which.TenantId.Should().Be(tenant);
            (await context.AgentWorkflowRuns.Where(r => r.TraceId == traceId).ToListAsync())
                .Should().ContainSingle().Which.TenantId.Should().Be(tenant);

            var diagnostics = await new AiObservabilityService(context, User(tenant)).GetDiagnosticsAsync(null);
            diagnostics.RecentLogs.Should().ContainSingle().Which.ToolsUsed.Should().Equal(tool);
        }
    }

    [Theory]
    [InlineData("Provider rejected " + FakeKey)]
    [InlineData("Authorization: Bearer " + FakeKey)]
    [InlineData("Login failed, password=" + FakeKey)]
    public async Task CredentialsInAnError_DoNotReachTheAuditOrWorkflowRows(string error)
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = Workflows(context, tenantId);
        var failed = await CreateWorkflowAsync(context, tenantId);
        var cancelled = await CreateWorkflowAsync(context, tenantId);

        await ActionLogger(context, tenantId).LogAsync(new AgentActionLogEntry
        {
            ToolName = "GetProducts",
            Success = false,
            FailureReason = error
        });
        await service.FailStepAsync(failed.Id, "read_inventory", error);
        await service.FailAsync(failed.Id, error);
        await service.CancelAsync(cancelled.Id, error);

        var stored = new List<string?> { (await context.AiCopilotAuditLogs.SingleAsync()).ErrorMessage };
        stored.AddRange(await context.AgentWorkflowRuns.Select(r => r.ErrorMessage).ToListAsync());
        stored.Add(await context.AgentWorkflowSteps.Where(s => s.WorkflowRunId == failed.Id).Select(s => s.Message).SingleAsync());

        stored.Should().HaveCount(4);
        stored.Should().OnlyContain(text => text != null && text.Contains("[redacted]") && !text.Contains(FakeKey));
    }

    [Fact]
    public async Task ErrorLongerThanTheColumn_IsShortened()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;

        await ActionLogger(context, tenantId).LogAsync(new AgentActionLogEntry
        {
            ToolName = "GetProducts",
            FailureReason = new string('x', 2500)
        });

        (await context.AiCopilotAuditLogs.SingleAsync()).ErrorMessage.Should().HaveLength(2000);
    }

    [Theory]
    [InlineData("\"usage\":{\"total_tokens\":9},", 18)]
    [InlineData("", null)]
    public async Task ModelLoopAnswer_WritesOneAuditRow_WithNullWhenUsageIsMissing(string usageJson, int? expected)
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        using var activity = StartRequest();

        var reply = await RunModelTurnAsync(context, tenantId, HttpStatusCode.OK,
            "{" + usageJson + "\"choices\":[{\"message\":{\"content\":null,\"tool_calls\":[{\"id\":\"call_1\",\"type\":\"function\",\"function\":{\"name\":\"GetRevenue\",\"arguments\":\"{}\"}}]}}]}",
            "{" + usageJson + "\"choices\":[{\"message\":{\"content\":\"Revenue is up.\"}}]}");

        reply.Should().Contain("Revenue is up.");
        var row = await context.AiCopilotAuditLogs.SingleAsync();
        row.TokenUsage.Should().Be(expected);
        row.Success.Should().BeTrue();
        row.TraceId.Should().Be(activity.TraceId.ToHexString());
        row.UserMessage.Should().BeNull();
        row.ToolsUsedJson.Should().Be("[\"GetRevenue\"]");
    }

    [Fact]
    public async Task ModelLoopProviderFailure_IsStoredAsAFailure()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;

        await RunModelTurnAsync(context, tenantId, HttpStatusCode.Unauthorized, "{\"error\":\"bad key\"}");

        var row = await context.AiCopilotAuditLogs.SingleAsync();
        row.Success.Should().BeFalse();
        row.ErrorMessage.Should().NotBeNullOrWhiteSpace();
        row.TokenUsage.Should().BeNull();
    }

    private static Activity StartRequest() =>
        new Activity("request").SetIdFormat(ActivityIdFormat.W3C).Start();

    private static ICurrentUserService User(Guid tenantId)
    {
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(u => u.TenantId).Returns(tenantId);
        user.SetupGet(u => u.UserId).Returns("user-1");
        return user.Object;
    }

    private static AgentWorkflowService Workflows(BusinessOSDbContext context, Guid tenantId) =>
        new(context, User(tenantId), NullLogger<AgentWorkflowService>.Instance);

    private static AgentActionLogger ActionLogger(BusinessOSDbContext context, Guid tenantId) =>
        new(new AiObservabilityService(context, User(tenantId)), NullLogger<AgentActionLogger>.Instance);

    private static Task<AgentWorkflowDto> CreateWorkflowAsync(BusinessOSDbContext context, Guid tenantId) =>
        Workflows(context, tenantId).CreateFromPlanAsync(
            new AgentWorkflowPlanDto
            {
                AgentKey = "adam",
                Title = "Check stock",
                Intent = AiCopilotIntent.Workflow,
                Steps = [new AgentPlannedStepDto { StepKey = "read_inventory", Title = "Read inventory", SortOrder = 0 }]
            },
            "user-1");

    private static async Task<string> RunModelTurnAsync(
        BusinessOSDbContext context,
        Guid tenantId,
        HttpStatusCode status,
        params string[] responses)
    {
        var intent = new AiIntentDetectionResult
        {
            Intent = AiCopilotIntent.ActionRead,
            Confidence = 0.9,
            SuggestedTools = [AiToolName.GetRevenue]
        };
        var parser = new Mock<IAgentIntentParser>();
        parser.Setup(p => p.Parse(It.IsAny<string>(), It.IsAny<AiPageContextDto>(), It.IsAny<AiMemoryStateDto>(), It.IsAny<string?>()))
            .Returns(intent);
        var pages = new Mock<IAiContextService>();
        pages.Setup(p => p.BuildPageContext(It.IsAny<AiChatRequest>()))
            .Returns(new AiPageContextDto { Url = "/", Module = "dashboard" });
        var memory = new Mock<IAiMemoryService>();
        memory.Setup(m => m.GetOrCreateSessionAsync(It.IsAny<AiChatRequest>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());
        memory.Setup(m => m.LoadAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiMemoryStateDto());
        var permissions = new Mock<IAiPermissionValidator>();
        permissions.Setup(p => p.ValidateIntent(It.IsAny<AiCopilotIntent>(), It.IsAny<IReadOnlyList<AiToolName>>()))
            .Returns(new AiPermissionCheckResult { Allowed = true });
        permissions.Setup(p => p.ValidateTool(It.IsAny<AiToolName>()))
            .Returns(new AiPermissionCheckResult { Allowed = true });
        var tool = new Mock<IAiTool>();
        tool.SetupGet(t => t.ToolName).Returns(AiToolName.GetRevenue);
        tool.SetupGet(t => t.Description).Returns("Invoiced revenue");
        tool.Setup(t => t.ExecuteWithArgsAsync(It.IsAny<AiCopilotExecutionContext>(), It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiToolResult { ToolName = "GetRevenue", Summary = "Revenue went up." });
        var registry = new Mock<IAiToolRegistry>();
        registry.SetupGet(r => r.AllTools).Returns([tool.Object]);
        var personas = new Mock<IAgentPersonaService>();
        personas.Setup(p => p.GetToolPermissionsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AgentToolPermissionsDto { AllowedTools = ["GetRevenue"] });
        personas.Setup(p => p.IsToolAllowedAsync(It.IsAny<string>(), It.IsAny<AiToolName>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var openAi = new OpenAiChatClient(
            new HttpClient(new StubHandler(status, new Queue<string>(responses))) { BaseAddress = new Uri("https://example.test/") },
            Options.Create(new AiOptions { OpenAiApiKey = "sk-test", OpenAiModel = "gpt-4o-mini" }),
            NullLogger<OpenAiChatClient>.Instance);
        var orchestrator = new AgentRuntimeOrchestrator(
            parser.Object,
            Mock.Of<IAgentPlanner>(),
            Workflows(context, tenantId),
            Mock.Of<IAgentToolExecutor>(),
            Mock.Of<IAiCopilotOrchestrator>(),
            pages.Object,
            memory.Object,
            permissions.Object,
            Mock.Of<IAiInsightService>(),
            User(tenantId),
            Mock.Of<ISaleOrderDraftService>(),
            new SophiaModelToolLoop(openAi, registry.Object, permissions.Object, NullLogger<SophiaModelToolLoop>.Instance, personas.Object),
            ActionLogger(context, tenantId),
            context,
            NullLogger<AgentRuntimeOrchestrator>.Instance);

        var reply = "";
        await foreach (var chunk in orchestrator.RunStreamAsync(
            new AgentChatRequest { Message = "How much revenue this month?" },
            "sophia",
            "en",
            new AgentPersonaDto { Key = "sophia", DisplayName = "Navla", RoleTitle = "Advisor", Specialty = "", SystemPersonaPrompt = "" }))
        {
            reply = chunk.FinalResponse?.Reply ?? reply;
        }

        return reply;
    }

    private sealed class StubHandler(HttpStatusCode status, Queue<string> bodies) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(bodies.Dequeue(), Encoding.UTF8, "application/json")
            });
    }
}
