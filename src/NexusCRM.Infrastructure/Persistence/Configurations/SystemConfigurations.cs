using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCRM.Domain.Entities;

namespace NexusCRM.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.Property(n => n.Title).HasMaxLength(150).IsRequired();
        builder.HasIndex(n => new { n.CompanyId, n.UserId, n.IsRead }).HasDatabaseName("IX_Notifications_CompanyId_UserId_IsRead");
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Property(a => a.EntityName).HasMaxLength(100).IsRequired();
        builder.Property(a => a.IpAddress).HasMaxLength(64);
        builder.Property(a => a.UserAgent).HasMaxLength(400);
        builder.Property(a => a.Changes).HasColumnType("jsonb");
        
        builder.HasIndex(a => new { a.CompanyId, a.CreatedAt }).HasDatabaseName("IX_AuditLogs_CompanyId_CreatedAt");
        builder.HasIndex(a => new { a.EntityName, a.EntityId }).HasDatabaseName("IX_AuditLogs_EntityName_EntityId");
    }
}