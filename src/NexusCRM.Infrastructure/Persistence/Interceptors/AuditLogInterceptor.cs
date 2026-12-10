using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Domain.Common;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Infrastructure.Persistence.Interceptors;

public class AuditLogInterceptor(ITenantProvider tenantProvider) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var auditEntries = new List<AuditLog>();
        var userId = tenantProvider.GetUserId();
        var companyId = tenantProvider.GetCompanyId();

        context.ChangeTracker.DetectChanges();

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
            {
                // Abaikan AuditLog itu sendiri agar tidak rekursif
                if (entry.Entity is AuditLog) continue;

                var auditEntry = new AuditLog
                {
                    CompanyId = companyId ?? (entry.Entity as ITenantEntity)?.CompanyId,
                    UserId = userId,
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id,
                    Action = entry.State switch
                    {
                        EntityState.Added => AuditAction.Create,
                        EntityState.Modified => AuditAction.Update,
                        EntityState.Deleted => AuditAction.Delete,
                        _ => AuditAction.Update
                    },
                    Changes = JsonSerializer.Serialize(GetChanges(entry)),
                    CreatedAt = DateTime.UtcNow
                };
                auditEntries.Add(auditEntry);
            }
        }

        if (auditEntries.Any())
        {
            context.Set<AuditLog>().AddRange(auditEntries);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static Dictionary<string, object?> GetChanges(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var changes = new Dictionary<string, object?>();
        foreach (var property in entry.Properties)
        {
            if (property.IsModified || entry.State == EntityState.Added || entry.State == EntityState.Deleted)
            {
                changes[property.Metadata.Name] = new
                {
                    Original = entry.State == EntityState.Added ? null : property.OriginalValue,
                    Current = entry.State == EntityState.Deleted ? null : property.CurrentValue
                };
            }
        }
        return changes;
    }
}