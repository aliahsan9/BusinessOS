using System.Text.Json;
using BusinessOS.API.Authorization;
using BusinessOS.Application.Common.Authorization;
using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessOS.API.Endpoints;

/// <summary>
/// Persisted, tenant-scoped Marketing API. Social publishing and provider analytics are deliberately
/// reported as unavailable until a real provider adapter is configured.
/// </summary>
public static class MarketingEndpoints
{
    public static void MapMarketingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/marketing").WithTags("Marketing")
            .RequireAuthorization().RequireRateLimiting("api");

        group.MapGet("/overview", async (IApplicationDbContext db, CancellationToken ct) =>
        {
            var campaigns = db.MarketingCampaigns;
            var content = db.MarketingContents;
            return Results.Ok(new
            {
                campaigns = await campaigns.CountAsync(ct),
                activeCampaigns = await campaigns.CountAsync(x => x.Status == "Active", ct),
                contentDrafts = await content.CountAsync(x => x.Status == "Draft", ct),
                contentInReview = await content.CountAsync(x => x.Status == "Review", ct),
                contentApproved = await content.CountAsync(x => x.Status == "Approved", ct),
                contentScheduled = await content.CountAsync(x => x.Status == "Scheduled", ct),
                contentPublished = await content.CountAsync(x => x.Status == "Published", ct),
                researchReports = await db.MarketingResearchReports.CountAsync(ct),
                publishJobsPending = await db.MarketingPublishJobs.CountAsync(x => x.Status == "Pending", ct),
                analyticsSnapshots = (int?)null,
                hasBrandProfile = await db.MarketingBrandProfiles.AnyAsync(ct),
                dataClassification = "Persisted tenant records; external provider metrics unavailable."
            });
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapGet("/brand", async (IApplicationDbContext db, CancellationToken ct) =>
            Results.Ok(await db.MarketingBrandProfiles.Select(x => new BrandDto(
                x.Id, x.BusinessName, x.Industry, x.Description, x.TargetAudience, x.BrandVoice,
                x.BrandValues, x.PreferredLanguage, x.BrandGuidelines, x.LogoAssetReference,
                x.Website, x.CreatedAt, x.UpdatedAt)).SingleOrDefaultAsync(ct)))
            .RequirePermission(PermissionCodes.NalvaView);

        group.MapPost("/brand", async (BrandWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.BusinessName))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["businessName"] = ["Business name is required."] });
            if (await db.MarketingBrandProfiles.AnyAsync(ct))
                return Results.Conflict(new { message = "A brand profile already exists for this tenant. Use PUT to update it." });
            var row = new MarketingBrandProfile();
            ApplyBrand(row, request);
            db.MarketingBrandProfiles.Add(row);
            await db.SaveChangesAsync(ct);
            return Results.Created("/api/v1/marketing/brand", ToBrand(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPut("/brand", async (BrandWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingBrandProfiles.SingleOrDefaultAsync(ct);
            if (row is null) return Results.NotFound();
            if (string.IsNullOrWhiteSpace(request.BusinessName))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["businessName"] = ["Business name is required."] });
            ApplyBrand(row, request);
            row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToBrand(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/campaigns", async (string? status, IApplicationDbContext db, CancellationToken ct) =>
        {
            var query = db.MarketingCampaigns.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
            var rows = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
            return Results.Ok(rows.Select(ToCampaign).ToList());
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapGet("/campaigns/{id:guid}", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingCampaigns.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return row is null ? Results.NotFound() : Results.Ok(ToCampaign(row));
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapPost("/campaigns", async (CampaignWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Objective))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title and objective are required."] });
            if (request.Budget < 0 || (request.StartDate.HasValue && request.EndDate.HasValue && request.EndDate < request.StartDate))
                return Results.BadRequest(new { message = "Budget must be non-negative and end date must not precede start date." });
            var row = new MarketingCampaign { Name = request.Title.Trim(), Objective = request.Objective.Trim() };
            ApplyCampaign(row, request);
            db.MarketingCampaigns.Add(row);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/v1/marketing/campaigns/{row.Id}", ToCampaign(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPut("/campaigns/{id:guid}", async (Guid id, CampaignWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Objective))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title and objective are required."] });
            if (request.Budget < 0 || (request.StartDate.HasValue && request.EndDate.HasValue && request.EndDate < request.StartDate))
                return Results.BadRequest(new { message = "Budget must be non-negative and end date must not precede start date." });
            ApplyCampaign(row, request);
            row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToCampaign(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapDelete("/campaigns/{id:guid}", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            row.IsDeleted = true;
            row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPost("/campaigns/{id:guid}/pause", (Guid id, IApplicationDbContext db, CancellationToken ct) =>
            SetCampaignStatus(id, "Paused", db, ct)).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/campaigns/{id:guid}/resume", (Guid id, IApplicationDbContext db, CancellationToken ct) =>
            SetCampaignStatus(id, "Active", db, ct)).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/content", async (string? status, Guid? campaignId, IApplicationDbContext db, CancellationToken ct) =>
        {
            var query = db.MarketingContents.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
            if (campaignId.HasValue) query = query.Where(x => x.CampaignId == campaignId);
            var rows = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
            return Results.Ok(rows.Select(ToContent).ToList());
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapGet("/content/{id:guid}", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return row is null ? Results.NotFound() : Results.Ok(ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapPost("/content", async (ContentWriteRequest request, HttpContext http, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title and body are required."] });
            if (request.CampaignId.HasValue && !await db.MarketingCampaigns.AnyAsync(x => x.Id == request.CampaignId, ct))
                return Results.BadRequest(new { message = "Campaign does not exist in the current tenant." });
            var row = new MarketingContent
            {
                Title = request.Title.Trim(), Body = request.Body, ContentType = request.ContentType ?? "General",
                Channel = request.Platform ?? "General", CampaignId = request.CampaignId,
                CreatedBy = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                MetadataJson = MergeContentMetadata(request, null)
            };
            db.MarketingContents.Add(row);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/v1/marketing/content/{row.Id}", ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPut("/content/{id:guid}", async (Guid id, ContentWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (row.Status != "Draft") return Results.Conflict(new { message = "Only draft content can be edited." });
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title and body are required."] });
            if (request.CampaignId.HasValue && !await db.MarketingCampaigns.AnyAsync(x => x.Id == request.CampaignId, ct))
                return Results.BadRequest(new { message = "Campaign does not exist in the current tenant." });
            row.Title = request.Title.Trim(); row.Body = request.Body; row.Channel = request.Platform ?? row.Channel;
            row.ContentType = request.ContentType ?? row.ContentType; row.CampaignId = request.CampaignId ?? row.CampaignId;
            row.MetadataJson = MergeContentMetadata(request, row.MetadataJson);
            row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPost("/content/{id:guid}/submit", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
            await TransitionContent(id, "Draft", "Review", db, ct)).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/content/{id:guid}/approve", async (Guid id, HttpContext http, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (row.Status != "Review") return Results.Conflict(new { message = "Only content awaiting review can be approved." });
            row.Status = "Approved"; row.ApprovedAt = DateTimeOffset.UtcNow;
            row.ApprovedBy = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaApprove);
        group.MapPost("/content/{id:guid}/reject", async (Guid id, RejectContentRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (row.Status != "Review") return Results.Conflict(new { message = "Only content awaiting review can be rejected." });
            row.Status = "Rejected"; row.RejectionReason = string.IsNullOrWhiteSpace(request.Reason) ? "Rejected by reviewer." : request.Reason.Trim(); row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaApprove);

        group.MapPost("/content/{id:guid}/schedule", async (Guid id, ScheduleRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (row.Status != "Approved") return Results.Conflict(new { message = "Only approved content can be scheduled." });
            if (request.RunAtUtc is null || request.RunAtUtc.Value <= DateTimeOffset.UtcNow)
                return Results.BadRequest(new { message = "A future UTC schedule time is required." });
            var key = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? $"marketing-content-{id:N}" : request.IdempotencyKey.Trim();
            var existing = await db.MarketingPublishJobs.SingleOrDefaultAsync(x => x.IdempotencyKey == key, ct);
            if (existing is not null && existing.ContentId != id) return Results.Conflict(new { message = "Idempotency key is already used by another content item." });
            if (existing is null)
            {
                existing = new MarketingPublishJob { ContentId = id, ScheduledAt = request.RunAtUtc.Value, IdempotencyKey = key };
                db.MarketingPublishJobs.Add(existing);
            }
            else { existing.ScheduledAt = request.RunAtUtc.Value; existing.Status = "Pending"; }
            row.Status = "Scheduled"; row.ScheduledAt = request.RunAtUtc.Value; row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { id = existing.Id, contentItemId = id, runAtUtc = existing.ScheduledAt, status = existing.Status, attempt = existing.AttemptCount, idempotencyKey = existing.IdempotencyKey, lastError = existing.LastError, publishingAvailable = false, message = "Persisted schedule only. No social-platform publisher is configured." });
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPost("/content/{id:guid}/archive", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (row is null) return Results.NotFound();
            if (row.Status == "Scheduled") return Results.Conflict(new { message = "Cancel or reschedule the pending job before archiving." });
            row.Status = "Archived"; row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToContent(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/calendar", async (DateTimeOffset? from, DateTimeOffset? to, string? view, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (!from.HasValue || !to.HasValue || to <= from) return Results.BadRequest(new { message = "Valid from and to date range is required." });
            var items = await db.MarketingContents.AsNoTracking()
                .Where(x => x.ScheduledAt >= from && x.ScheduledAt < to)
                .OrderBy(x => x.ScheduledAt).Select(x => ToContent(x)).ToListAsync(ct);
            return Results.Ok(new { from, to, view = view ?? "month", items });
        }).RequirePermission(PermissionCodes.NalvaView);

        group.MapPost("/calendar/reschedule", async (RescheduleRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (request.RunAtUtc <= DateTimeOffset.UtcNow)
                return Results.BadRequest(new { message = "A future UTC schedule time is required." });
            var content = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == request.ContentId, ct);
            if (content is null) return Results.NotFound();
            if (content.Status != "Scheduled")
                return Results.Conflict(new { message = "Only scheduled content can be rescheduled." });
            var job = await db.MarketingPublishJobs
                .Where(x => x.ContentId == content.Id && x.Status == "Pending")
                .OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync(ct);
            if (job is null) return Results.Conflict(new { message = "No pending publishing job exists for this content." });
            job.ScheduledAt = request.RunAtUtc;
            job.UpdatedAt = DateTime.UtcNow;
            content.ScheduledAt = request.RunAtUtc;
            content.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { contentItemId = content.Id, runAtUtc = job.ScheduledAt, status = job.Status, publishingAvailable = false });
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapPost("/content/{id:guid}/cancel-schedule", async (Guid id, IApplicationDbContext db, CancellationToken ct) =>
        {
            var content = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (content is null) return Results.NotFound();
            if (content.Status != "Scheduled") return Results.Conflict(new { message = "Content is not scheduled." });
            var jobs = await db.MarketingPublishJobs.Where(x => x.ContentId == id && x.Status == "Pending").ToListAsync(ct);
            foreach (var job in jobs) { job.Status = "Cancelled"; job.UpdatedAt = DateTime.UtcNow; }
            content.Status = "Approved";
            content.ScheduledAt = null;
            content.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToContent(content));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/research", async (string? kind, IApplicationDbContext db, CancellationToken ct) =>
        {
            var query = db.MarketingResearchReports.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(kind)) query = query.Where(x => x.ResearchType == kind);
            var rows = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
            return Results.Ok(rows.Select(ToResearch).ToList());
        }).RequirePermission(PermissionCodes.NalvaView);
        group.MapPost("/research", async (ResearchWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title and findings are required."] });
            var row = new MarketingResearchReport { Title = request.Title.Trim(), ResearchType = request.Kind ?? "General", Description = request.Description, Findings = request.Body, SourceReferencesJson = request.SourcesJson, Status = "Recorded" };
            db.MarketingResearchReports.Add(row);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/v1/marketing/research/{row.Id}", ToResearch(row));
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/analytics", async (IApplicationDbContext db, CancellationToken ct) => Results.Ok(new
        {
            campaignCount = await db.MarketingCampaigns.CountAsync(ct),
            activeCampaignCount = await db.MarketingCampaigns.CountAsync(x => x.Status == "Active", ct),
            contentCount = await db.MarketingContents.CountAsync(ct),
            draftCount = await db.MarketingContents.CountAsync(x => x.Status == "Draft", ct),
            reviewCount = await db.MarketingContents.CountAsync(x => x.Status == "Review", ct),
            scheduledCount = await db.MarketingContents.CountAsync(x => x.Status == "Scheduled", ct),
            publishedCount = await db.MarketingContents.CountAsync(x => x.Status == "Published", ct),
            pendingPublishingJobs = await db.MarketingPublishJobs.CountAsync(x => x.Status == "Pending", ct),
            researchReportCount = await db.MarketingResearchReports.CountAsync(ct),
            externalMetrics = new { available = false, reason = "No social-platform analytics provider is configured." }
        })).RequirePermission(PermissionCodes.NalvaView);

        group.MapGet("/policy", async (IApplicationDbContext db, CancellationToken ct) =>
            Results.Ok(await db.MarketingPolicies.AsNoTracking().OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(ct)))
            .RequirePermission(PermissionCodes.NalvaView);
        group.MapPost("/policy", async (PolicyWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new { message = "Policy name is required." });
            if (await db.MarketingPolicies.AnyAsync(ct)) return Results.Conflict(new { message = "A policy already exists. Use PUT to update it." });
            var row = new MarketingPolicy { Name = request.Name.Trim(), Description = request.Description, RulesJson = request.RulesJson ?? "{}", Enabled = request.Enabled };
            db.MarketingPolicies.Add(row); await db.SaveChangesAsync(ct); return Results.Created("/api/v1/marketing/policy", row);
        }).RequirePermission(PermissionCodes.NalvaManage);
        group.MapPut("/policy", async (PolicyWriteRequest request, IApplicationDbContext db, CancellationToken ct) =>
        {
            var row = await db.MarketingPolicies.OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(ct);
            if (row is null) return Results.NotFound();
            if (string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new { message = "Policy name is required." });
            row.Name = request.Name.Trim(); row.Description = request.BrandDescription; row.RulesJson = request.RulesJson ?? "{}"; row.Enabled = request.Enabled; row.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct); return Results.Ok(row);
        }).RequirePermission(PermissionCodes.NalvaManage);

        group.MapGet("/accounts", () => Results.Problem(title: "Marketing account adapter unavailable", detail: "Use the existing Integrations marketplace for provider connection state. No dedicated Marketing account adapter is configured.", statusCode: StatusCodes.Status501NotImplemented))
            .RequirePermission(PermissionCodes.NalvaView);
        group.MapGet("/reports/performance", () => Results.Problem(
            title: "Performance reporting unavailable",
            detail: "No social-platform analytics provider is configured. Engagement, reach, clicks, conversions and ROI are not measured by this API.",
            statusCode: StatusCodes.Status501NotImplemented))
            .RequirePermission(PermissionCodes.NalvaView);
        group.MapGet("/assets", () => Results.Problem(
            title: "Marketing asset listing unavailable",
            detail: "The current Marketing API does not yet expose a tenant-safe asset metadata adapter. No mock assets are returned.",
            statusCode: StatusCodes.Status501NotImplemented))
            .RequirePermission(PermissionCodes.NalvaView);
        group.MapPost("/analytics/sync", () => Results.Problem(
            title: "Analytics synchronization unavailable",
            detail: "A provider analytics integration is required before metrics can be synchronized.",
            statusCode: StatusCodes.Status501NotImplemented))
            .RequirePermission(PermissionCodes.NalvaManage);
        group.MapPost("/assets/graphic", () => Results.Problem(
            title: "Graphic generation unavailable",
            detail: "No graphic-generation/storage provider is configured for Marketing assets.",
            statusCode: StatusCodes.Status501NotImplemented))
            .RequirePermission(PermissionCodes.NalvaManage);
    }

    private static async Task<IResult> SetCampaignStatus(Guid id, string status, IApplicationDbContext db, CancellationToken ct)
    {
        var row = await db.MarketingCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return Results.NotFound();
        row.Status = status; row.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return Results.Ok(ToCampaign(row));
    }

    private static async Task<IResult> TransitionContent(Guid id, string expected, string next, IApplicationDbContext db, CancellationToken ct)
    {
        var row = await db.MarketingContents.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return Results.NotFound();
        if (row.Status != expected) return Results.Conflict(new { message = $"Content must be in {expected} state." });
        row.Status = next; row.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return Results.Ok(ToContent(row));
    }

    private static void ApplyBrand(MarketingBrandProfile row, BrandWriteRequest request)
    {
        row.BusinessName = request.BusinessName.Trim(); row.Description = request.Description;
        row.Industry = request.Industry; row.Website = request.Website; row.BrandVoice = request.BrandVoice;
        row.TargetAudience = request.TargetAudience; row.BrandValues = request.BrandValues;
        row.PreferredLanguage = request.PreferredLanguage; row.BrandGuidelines = request.BrandGuidelines;
        row.LogoAssetReference = request.LogoUrl;
    }

    private static BrandDto ToBrand(MarketingBrandProfile x) => new(x.Id, x.BusinessName, x.Industry, x.Description, x.TargetAudience, x.BrandVoice, x.BrandValues, x.PreferredLanguage, x.BrandGuidelines, x.LogoAssetReference, x.Website, x.CreatedAt, x.UpdatedAt);
    private static object ToCampaign(MarketingCampaign x) => new { id = x.Id, title = x.Name, objective = x.Objective, targetAudience = x.TargetAudience, startDate = x.StartDate, endDate = x.EndDate, status = x.Status, strategyBody = x.Description, createdAt = x.CreatedAt, channel = x.Channel, budget = x.Budget };
    private static object ToContent(MarketingContent x)
    {
        var metadata = ReadContentMetadata(x.MetadataJson);
        return new { id = x.Id, campaignId = x.CampaignId, title = x.Title, body = x.Body,
            platform = x.Channel, contentType = x.ContentType, caption = metadata.Caption,
            hashtagsJson = metadata.HashtagsJson, callToAction = metadata.CallToAction,
            suggestedPublishAt = metadata.SuggestedPublishAt, imageAssetIdsJson = metadata.ImageAssetIdsJson,
            approvalStatus = x.Status, scheduledPublishAt = x.ScheduledAt, approvedAt = x.ApprovedAt,
            rejectedReason = x.RejectionReason, createdAt = x.CreatedAt };
    }

    private static string MergeContentMetadata(ContentWriteRequest request, string? currentJson)
    {
        var current = ReadContentMetadata(currentJson);
        return JsonSerializer.Serialize(new ContentMetadata(
            request.Caption ?? current.Caption,
            request.HashtagsJson ?? current.HashtagsJson,
            request.CallToAction ?? current.CallToAction,
            request.SuggestedPublishAt ?? current.SuggestedPublishAt,
            request.ImageAssetIdsJson ?? current.ImageAssetIdsJson));
    }

    private static ContentMetadata ReadContentMetadata(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new ContentMetadata(null, null, null, null, null);
        try { return JsonSerializer.Deserialize<ContentMetadata>(json) ?? new ContentMetadata(null, null, null, null, null); }
        catch (JsonException) { return new ContentMetadata(null, null, null, null, null); }
    }
    private static object ToResearch(MarketingResearchReport x) => new { id = x.Id, kind = x.ResearchType, title = x.Title, body = x.Findings, sourcesJson = x.SourceReferencesJson, generatedAt = x.CreatedAt, status = x.Status, fabricated = false };

    private sealed record BrandDto(Guid Id, string BusinessName, string? Industry, string? BrandDescription, string? TargetAudience, string? BrandVoice, string? BrandValues, string? PreferredLanguage, string? BrandGuidelines, string? LogoUrl, string? Website, DateTime CreatedAt, DateTime? UpdatedAt);
    private sealed record BrandWriteRequest(string BusinessName, string? BrandDescription, string? Industry, string? Website, string? BrandVoice, string? TargetAudience, string? BrandValues, string? PreferredLanguage, string? BrandGuidelines, string? LogoUrl);
    private sealed record CampaignWriteRequest(string Title, string Objective, string? TargetAudience, string? StrategyBody, DateTimeOffset? StartDate, DateTimeOffset? EndDate, decimal? Budget, string? Channel, string? Status);
    private sealed record ContentWriteRequest(
        string Title, string Body, string? Platform, string? ContentType, Guid? CampaignId,
        string? Caption, string? HashtagsJson, string? CallToAction, string? SuggestedPublishAt,
        string? ImageAssetIdsJson); 
    private sealed record ContentMetadata(
        string? Caption, string? HashtagsJson, string? CallToAction,
        string? SuggestedPublishAt, string? ImageAssetIdsJson);
    private sealed record RejectContentRequest(string Reason);
    private sealed record ScheduleRequest(DateTimeOffset? RunAtUtc, string? IdempotencyKey);
    private sealed record RescheduleRequest(Guid ContentId, DateTimeOffset RunAtUtc);
    private sealed record ResearchWriteRequest(string Title, string? Kind, string? Description, string Body, string? SourcesJson);
    private sealed record PolicyWriteRequest(string Name, string? Description, string? RulesJson, bool Enabled = true);

    private static void ApplyCampaign(MarketingCampaign row, CampaignWriteRequest request)
    {
        row.Name = request.Title.Trim(); row.Objective = request.Objective.Trim(); row.TargetAudience = request.TargetAudience;
        row.Description = request.StrategyBody; row.StartDate = request.StartDate; row.EndDate = request.EndDate;
        row.Budget = request.Budget; row.Channel = request.Channel ?? "General"; row.Status = request.Status ?? row.Status;
    }
}
