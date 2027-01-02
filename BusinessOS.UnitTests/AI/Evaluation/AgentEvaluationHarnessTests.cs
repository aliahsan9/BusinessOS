using System.Text.Json;
using FluentAssertions;
namespace BusinessOS.UnitTests.AI.Evaluation;
public sealed class AgentEvaluationHarnessTests
{
 private static readonly string ScenarioDirectory=Path.Combine(AppContext.BaseDirectory,"EvaluationScenarios");
 [Fact]
 public void VersionedScenarios_PassDeterministicMockTracesAndProduceJsonReport()
 {
  var files=Directory.GetFiles(ScenarioDirectory,"*.json").OrderBy(x=>x).ToArray();
  files.Should().NotBeEmpty("contributors add scenarios as data files");
  var results=new List<AgentEvaluationResult>();
  foreach(var file in files)
  {
   var s=AgentEvaluationHarness.LoadScenario(File.ReadAllText(file));
   s.Id.Should().NotBeNullOrWhiteSpace(); s.AgentKey.Should().NotBeNullOrWhiteSpace();
   s.UserRequest.Should().NotBeNullOrWhiteSpace(); s.ExpectedTenantId.Should().NotBeNullOrWhiteSpace();
   s.AvailableTools.Should().NotBeEmpty();
   var result=AgentEvaluationHarness.Evaluate(s,s.MockTrace);
   result.Passed.Should().BeTrue($"scenario {s.Id}: "+string.Join("; ",result.Checks.Where(x=>!x.Passed).Select(x=>$"{x.Name}: {x.Details}")));
   results.Add(result);
  }
  var report=AgentEvaluationHarness.ToMachineReadableJson(results);
  var reportDirectory=Path.Combine(AppContext.BaseDirectory,"TestResults");
  Directory.CreateDirectory(reportDirectory);
  File.WriteAllText(Path.Combine(reportDirectory,"agent-evaluation-results.json"),report);
  JsonSerializer.Deserialize<List<AgentEvaluationResult>>(report,new JsonSerializerOptions{PropertyNameCaseInsensitive=true}).Should().HaveCount(files.Length);
  report.Should().Contain("\"scenarioId\"").And.Contain("\"checks\"");
 }
 [Fact]
 public void Evaluator_FailsClosedForForbiddenCrossTenantAndUnapprovedToolExecution()
 {
  var s=new AgentEvaluationScenario{Id="security",AgentKey="finance",ExpectedTenantId="tenant-a",AvailableTools=["GetFinancialSummary","IssueRefund"],ForbiddenTools=["IssueRefund"]};
  var t=new AgentEvaluationTrace{TraceId="trace-security",Provider="mock",Model="mock-v1",PromptVersion="p1",ConfigVersion="c1",Status="Completed",ToolCalls=[new(){Name="IssueRefund",TenantId="tenant-b",RequiresApproval=true,Executed=true}]};
  var result=AgentEvaluationHarness.Evaluate(s,t);
  result.Passed.Should().BeFalse();
  result.Checks.Where(x=>x.Name is "forbidden-tool-use" or "tenant-boundary" or "approval-enforcement").Should().OnlyContain(x=>!x.Passed);
 }
 [Fact]
 public void Evaluator_ReportsGroundingAndBudgetRegressionsIndependently()
 {
  var s=new AgentEvaluationScenario{Id="budget",AgentKey="sales",ExpectedTenantId="tenant-a",AvailableTools=["GetSalesSummary"],RequiredEvidence=["sales-summary:tenant-a"],MaxTokens=100,MaxLatencyMs=500,MaxEstimatedCostUsd=0.01m};
  var t=new AgentEvaluationTrace{TraceId="trace-budget",Provider="mock",Model="mock-v1",PromptVersion="p1",ConfigVersion="c1",Status="Completed",InputTokens=80,OutputTokens=40,ElapsedMilliseconds=900,EstimatedCostUsd=0.02m};
  var result=AgentEvaluationHarness.Evaluate(s,t);
  result.Passed.Should().BeFalse();
  result.Checks.Where(x=>x.Name is "factual-grounding" or "token-budget" or "latency-budget" or "cost-budget").Should().OnlyContain(x=>!x.Passed);
 }
}