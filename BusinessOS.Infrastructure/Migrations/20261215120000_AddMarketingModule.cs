using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using BusinessOS.Infrastructure.Data;

namespace BusinessOS.Infrastructure.Migrations;

[DbContext(typeof(BusinessOSDbContext))]
[Migration("20261215120000_AddMarketingModule")]
public sealed partial class AddMarketingModule : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [MarketingBrandProfiles] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [BusinessName] nvarchar(200) NOT NULL,
                [Description] nvarchar(4000) NULL,
                [Industry] nvarchar(120) NULL,
                [Website] nvarchar(500) NULL,
                [BrandVoice] nvarchar(2000) NULL,
                [TargetAudience] nvarchar(2000) NULL,
                [BrandValues] nvarchar(4000) NULL,
                [PreferredLanguage] nvarchar(40) NULL,
                [BrandGuidelines] nvarchar(8000) NULL,
                [LogoAssetReference] nvarchar(500) NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingBrandProfiles_IsDeleted] DEFAULT 0
            );
            CREATE UNIQUE INDEX [IX_MarketingBrandProfiles_TenantId] ON [MarketingBrandProfiles]([TenantId]) WHERE [IsDeleted] = 0;

            CREATE TABLE [MarketingCampaigns] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [Name] nvarchar(200) NOT NULL,
                [Description] nvarchar(4000) NULL,
                [Objective] nvarchar(1000) NOT NULL,
                [Channel] nvarchar(80) NOT NULL,
                [Status] nvarchar(40) NOT NULL,
                [StartDate] datetimeoffset NULL,
                [EndDate] datetimeoffset NULL,
                [Budget] decimal(18,2) NULL,
                [TargetAudience] nvarchar(2000) NULL,
                [MetadataJson] nvarchar(max) NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingCampaigns_IsDeleted] DEFAULT 0
            );
            CREATE INDEX [IX_MarketingCampaigns_TenantId_Status_StartDate] ON [MarketingCampaigns]([TenantId],[Status],[StartDate]);

            CREATE TABLE [MarketingContents] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [CampaignId] uniqueidentifier NULL,
                [Title] nvarchar(300) NOT NULL,
                [Body] nvarchar(max) NOT NULL,
                [ContentType] nvarchar(60) NOT NULL,
                [Channel] nvarchar(80) NOT NULL,
                [Status] nvarchar(40) NOT NULL,
                [ScheduledAt] datetimeoffset NULL,
                [PublishedAt] datetimeoffset NULL,
                [CreatedBy] nvarchar(450) NULL,
                [ApprovedBy] nvarchar(450) NULL,
                [ApprovedAt] datetimeoffset NULL,
                [RejectionReason] nvarchar(2000) NULL,
                [MetadataJson] nvarchar(max) NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingContents_IsDeleted] DEFAULT 0,
                CONSTRAINT [FK_MarketingContents_MarketingCampaigns_CampaignId] FOREIGN KEY ([CampaignId]) REFERENCES [MarketingCampaigns]([Id]) ON DELETE NO ACTION
            );
            CREATE INDEX [IX_MarketingContents_CampaignId] ON [MarketingContents]([CampaignId]);
            CREATE INDEX [IX_MarketingContents_TenantId_Status_CreatedAt] ON [MarketingContents]([TenantId],[Status],[CreatedAt]);
            CREATE INDEX [IX_MarketingContents_TenantId_ScheduledAt] ON [MarketingContents]([TenantId],[ScheduledAt]);

            CREATE TABLE [MarketingPublishJobs] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [ContentId] uniqueidentifier NOT NULL,
                [ScheduledAt] datetimeoffset NOT NULL,
                [Status] nvarchar(30) NOT NULL,
                [AttemptCount] int NOT NULL,
                [IdempotencyKey] nvarchar(160) NOT NULL,
                [LastError] nvarchar(2000) NULL,
                [StartedAt] datetimeoffset NULL,
                [CompletedAt] datetimeoffset NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingPublishJobs_IsDeleted] DEFAULT 0,
                CONSTRAINT [FK_MarketingPublishJobs_MarketingContents_ContentId] FOREIGN KEY ([ContentId]) REFERENCES [MarketingContents]([Id]) ON DELETE NO ACTION
            );
            CREATE INDEX [IX_MarketingPublishJobs_ContentId] ON [MarketingPublishJobs]([ContentId]);
            CREATE UNIQUE INDEX [IX_MarketingPublishJobs_TenantId_IdempotencyKey] ON [MarketingPublishJobs]([TenantId],[IdempotencyKey]);
            CREATE INDEX [IX_MarketingPublishJobs_TenantId_Status_ScheduledAt] ON [MarketingPublishJobs]([TenantId],[Status],[ScheduledAt]);

            CREATE TABLE [MarketingResearchReports] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [Title] nvarchar(250) NOT NULL,
                [ResearchType] nvarchar(80) NOT NULL,
                [Description] nvarchar(4000) NULL,
                [Findings] nvarchar(max) NOT NULL,
                [SourceReferencesJson] nvarchar(max) NULL,
                [Status] nvarchar(40) NOT NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingResearchReports_IsDeleted] DEFAULT 0
            );
            CREATE INDEX [IX_MarketingResearchReports_TenantId_CreatedAt] ON [MarketingResearchReports]([TenantId],[CreatedAt]);

            CREATE TABLE [MarketingPolicies] (
                [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                [TenantId] uniqueidentifier NOT NULL,
                [Name] nvarchar(150) NOT NULL,
                [Description] nvarchar(2000) NULL,
                [RulesJson] nvarchar(max) NOT NULL,
                [Enabled] bit NOT NULL,
                [CreatedAt] datetime2 NOT NULL,
                [UpdatedAt] datetime2 NULL,
                [IsDeleted] bit NOT NULL CONSTRAINT [DF_MarketingPolicies_IsDeleted] DEFAULT 0
            );
            CREATE UNIQUE INDEX [IX_MarketingPolicies_TenantId_Name] ON [MarketingPolicies]([TenantId],[Name]) WHERE [IsDeleted] = 0;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS [MarketingPublishJobs];
            DROP TABLE IF EXISTS [MarketingContents];
            DROP TABLE IF EXISTS [MarketingPolicies];
            DROP TABLE IF EXISTS [MarketingResearchReports];
            DROP TABLE IF EXISTS [MarketingCampaigns];
            DROP TABLE IF EXISTS [MarketingBrandProfiles];
            """);
    }
}
