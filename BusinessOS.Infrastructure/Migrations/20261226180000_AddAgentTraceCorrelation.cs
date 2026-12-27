using BusinessOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessOS.Infrastructure.Migrations;

[DbContext(typeof(BusinessOSDbContext))]
[Migration("20261226180000_AddAgentTraceCorrelation")]
public partial class AddAgentTraceCorrelation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "TraceId",
            table: "AgentWorkflowRuns",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TraceId",
            table: "AiCopilotAuditLogs",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "WorkflowRunId",
            table: "AiCopilotAuditLogs",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "StepKey",
            table: "AiCopilotAuditLogs",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "StepKey", table: "AiCopilotAuditLogs");
        migrationBuilder.DropColumn(name: "WorkflowRunId", table: "AiCopilotAuditLogs");
        migrationBuilder.DropColumn(name: "TraceId", table: "AiCopilotAuditLogs");
        migrationBuilder.DropColumn(name: "TraceId", table: "AgentWorkflowRuns");
    }
}
