using BusinessOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessOS.Infrastructure.Data.Configurations;

public sealed class MarketingBrandProfileConfiguration : IEntityTypeConfiguration<MarketingBrandProfile>
{
    public void Configure(EntityTypeBuilder<MarketingBrandProfile> builder)
    {
        builder.ToTable("MarketingBrandProfiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BusinessName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Industry).HasMaxLength(120);
        builder.Property(x => x.Website).HasMaxLength(500);
        builder.Property(x => x.BrandVoice).HasMaxLength(2000);
        builder.Property(x => x.TargetAudience).HasMaxLength(2000);
        builder.Property(x => x.BrandValues).HasMaxLength(4000);
        builder.Property(x => x.PreferredLanguage).HasMaxLength(40);
        builder.Property(x => x.BrandGuidelines).HasMaxLength(8000);
        builder.Property(x => x.LogoAssetReference).HasMaxLength(500);
        builder.HasIndex(x => x.TenantId).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public sealed class MarketingCampaignConfiguration : IEntityTypeConfiguration<MarketingCampaign>
{
    public void Configure(EntityTypeBuilder<MarketingCampaign> builder)
    {
        builder.ToTable("MarketingCampaigns");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Objective).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Channel).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Budget).HasPrecision(18, 2);
        builder.Property(x => x.TargetAudience).HasMaxLength(2000);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");
        builder.HasIndex(x => new { x.TenantId, x.Status, x.StartDate });
        builder.HasOne<MarketingCampaign>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MarketingContentConfiguration : IEntityTypeConfiguration<MarketingContent>
{
    public void Configure(EntityTypeBuilder<MarketingContent> builder)
    {
        builder.ToTable("MarketingContents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Body).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(60).IsRequired();
        builder.Property(x => x.Channel).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(40).IsRequired();
        builder.Property(x => x.CreatedBy).HasMaxLength(450);
        builder.Property(x => x.ApprovedBy).HasMaxLength(450);
        builder.Property(x => x.RejectionReason).HasMaxLength(2000);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");
        builder.HasIndex(x => new { x.TenantId, x.Status, x.CreatedAt });
        builder.HasIndex(x => new { x.TenantId, x.ScheduledAt });
        builder.HasOne(x => x.Campaign).WithMany(x => x.ContentItems)
            .HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MarketingPublishJobConfiguration : IEntityTypeConfiguration<MarketingPublishJob>
{
    public void Configure(EntityTypeBuilder<MarketingPublishJob> builder)
    {
        builder.ToTable("MarketingPublishJobs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.IdempotencyKey).HasMaxLength(160).IsRequired();
        builder.Property(x => x.LastError).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.IdempotencyKey }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.Status, x.ScheduledAt });
        builder.HasOne(x => x.Content).WithMany(x => x.PublishingJobs)
            .HasForeignKey(x => x.ContentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MarketingResearchReportConfiguration : IEntityTypeConfiguration<MarketingResearchReport>
{
    public void Configure(EntityTypeBuilder<MarketingResearchReport> builder)
    {
        builder.ToTable("MarketingResearchReports");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
        builder.Property(x => x.ResearchType).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Findings).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.SourceReferencesJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.Status).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.CreatedAt });
    }
}

public sealed class MarketingPolicyConfiguration : IEntityTypeConfiguration<MarketingPolicy>
{
    public void Configure(EntityTypeBuilder<MarketingPolicy> builder)
    {
        builder.ToTable("MarketingPolicies");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.RulesJson).HasColumnType("nvarchar(max)").IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.Name }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
