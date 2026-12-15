using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BusinessOS.Infrastructure.Migrations;

public sealed partial class AddMarketingModule
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        BusinessOSDbContextModelSnapshot.ApplyTo(modelBuilder);
}
