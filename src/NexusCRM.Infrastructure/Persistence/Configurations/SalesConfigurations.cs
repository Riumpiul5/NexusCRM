using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCRM.Domain.Entities;

namespace NexusCRM.Infrastructure.Persistence.Configurations;

public class OpportunityConfiguration : IEntityTypeConfiguration<Opportunity>
{
    public void Configure(EntityTypeBuilder<Opportunity> builder)
    {
        builder.Property(o => o.Name).HasMaxLength(150).IsRequired();
        builder.Property(o => o.Amount).HasPrecision(18, 2);
        builder.HasIndex(o => new { o.CompanyId, o.PipelineStageId }).HasDatabaseName("IX_Opportunities_CompanyId_PipelineStageId");
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
        builder.Property(p => p.UnitPrice).HasPrecision(18, 2);
        
        builder.HasIndex(p => new { p.CompanyId, p.Sku }).IsUnique().HasDatabaseName("UX_Products_CompanyId_Sku");
    }
}

public class QuotationConfiguration : IEntityTypeConfiguration<Quotation>
{
    public void Configure(EntityTypeBuilder<Quotation> builder)
    {
        builder.Property(q => q.QuotationNumber).HasMaxLength(50).IsRequired();
        builder.Property(q => q.TotalAmount).HasPrecision(18, 2);
        
        builder.HasIndex(q => new { q.CompanyId, q.QuotationNumber }).IsUnique().HasDatabaseName("UX_Quotations_CompanyId_QuotationNumber");
    }
}