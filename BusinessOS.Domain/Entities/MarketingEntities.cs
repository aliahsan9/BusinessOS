using BusinessOS.Domain.Common;

namespace BusinessOS.Domain.Entities;

/// <summary>Tenant-owned marketing brand profile.</summary>
public sealed class MarketingBrandProfile : AuditableEntity
{
    public Guid TenantId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? BrandVoice { get; set; }
    public string? TargetAudience { get; set; }
    public string? BrandValues { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? BrandGuidelines { get; set; }
    public string? LogoAssetReference { get; set; }
}

/// <summary>Tenant-owned marketing campaign.</summary>
public sealed class MarketingCampaign : AuditableEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Objective { get; set; } = string.Empty;
    public string Channel { get; set; } = "General";
    public string Status { get; set; } = "Draft";
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public string? TargetAudience { get; set; }
    public string? MetadataJson { get; set; }
    public ICollection<MarketingContent> ContentItems { get; set; } = new List<MarketingContent>();
}

/// <summary>Tenant-owned marketing content and approval lifecycle.</summary>
public sealed class MarketingContent : AuditableEntity
{
    public Guid TenantId { get; set; }
    public Guid? CampaignId { get; set; }
    public MarketingCampaign? Campaign { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string ContentType { get; set; } = "General";
    public string Channel { get; set; } = "General";
    public string Status { get; set; } = "Draft";
    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public string? MetadataJson { get; set; }
    public ICollection<MarketingPublishJob> PublishingJobs { get; set; } = new List<MarketingPublishJob>();
}

/// <summary>Persistent scheduling record. Completion means locally processed, not provider publication.</summary>
public sealed class MarketingPublishJob : AuditableEntity
{
    public Guid TenantId { get; set; }
    public Guid ContentId { get; set; }
    public MarketingContent? Content { get; set; }
    public DateTimeOffset ScheduledAt { get; set; }
    public string Status { get; set; } = "Pending";
    public int AttemptCount { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public string? LastError { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

/// <summary>Tenant-owned research notes; findings are user-supplied, not generated or verified by this module.</summary>
public sealed class MarketingResearchReport : AuditableEntity
{
    public Guid TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ResearchType { get; set; } = "General";
    public string? Description { get; set; }
    public string Findings { get; set; } = string.Empty;
    public string? SourceReferencesJson { get; set; }
    public string Status { get; set; } = "Draft";
}

/// <summary>Tenant-owned marketing policy settings.</summary>
public sealed class MarketingPolicy : AuditableEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "Default";
    public string? Description { get; set; }
    public string RulesJson { get; set; } = "{}";
    public bool Enabled { get; set; } = true;
}
