using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Domain.Common;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Entities.Identity;

namespace NexusCRM.Infrastructure.Persistence;

public class NexusCrmDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly ITenantProvider _tenantProvider;
    private Guid? CurrentCompanyId => _tenantProvider.GetCompanyId();

    public NexusCrmDbContext(DbContextOptions<NexusCrmDbContext> options, ITenantProvider tenantProvider) 
        : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<LeadSource> LeadSources => Set<LeadSource>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<PipelineStage> PipelineStages => Set<PipelineStage>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<QuotationItem> QuotationItems => Set<QuotationItem>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AiConversation> AiConversations => Set<AiConversation>();
    public DbSet<AiMessage> AiMessages => Set<AiMessage>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamptz");
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("public");
        builder.ApplyConfigurationsFromAssembly(typeof(NexusCrmDbContext).Assembly);

        // Penamaan tabel Identity
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

        // Global Query Filter untuk Tenant Isolation & Soft Delete
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var isTenantEntity = typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType);
            var isSoftDeletable = typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType);

            if (isTenantEntity || isSoftDeletable)
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                Expression? body = null;

                if (isSoftDeletable)
                {
                    var isDeletedProperty = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
                    // Menggunakan Expression.Not (!e.IsDeleted) lebih aman dan bersih dari Equal(false)
                    body = Expression.Not(isDeletedProperty); 
                }

                if (isTenantEntity)
                {
                    var companyIdProperty = Expression.Property(parameter, nameof(ITenantEntity.CompanyId)); // Tipe: Guid
                    var companyIdValue = Expression.Property(Expression.Constant(this), nameof(CurrentCompanyId)); // Tipe: Guid?

                    // PERBAIKAN UTAMA: Ubah (Cast) properti CompanyId dari Guid menjadi Guid? 
                    // agar sejajar dengan CurrentCompanyId dan tidak error saat nilainya null.
                    var companyIdNullableProperty = Expression.Convert(companyIdProperty, typeof(Guid?));
                    
                    // Filter: e.CompanyId == CurrentCompanyId || CurrentCompanyId == null
                    var tenantFilter = Expression.OrElse(
                        Expression.Equal(companyIdNullableProperty, companyIdValue),
                        Expression.Equal(companyIdValue, Expression.Constant(null, typeof(Guid?)))
                    );
                    
                    body = body == null ? tenantFilter : Expression.AndAlso(body, tenantFilter);
                }

                if (body != null)
                {
                    builder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
                }
            }
        }
    }

    public override int SaveChanges() => SaveChangesAsync().GetAwaiter().GetResult();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditRules();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditRules()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = null;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    break;
            }
        }
    }
}