using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCRM.Domain.Entities;

namespace NexusCRM.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(50);
        builder.Property(c => c.Industry).HasMaxLength(100);
        
        // Index untuk performa pencarian dan isolasi tenant
        builder.HasIndex(c => new { c.CompanyId, c.Name }).HasDatabaseName("IX_Customers_CompanyId_Name");
        builder.HasIndex(c => new { c.CompanyId, c.Code }).IsUnique().HasFilter("\"Code\" IS NOT NULL").HasDatabaseName("UX_Customers_CompanyId_Code");
        
        builder.HasOne(c => c.Company).WithMany(c => c.Customers).HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.Property(c => c.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.LastName).HasMaxLength(100);
        builder.Property(c => c.Email).HasMaxLength(150);
        
        builder.HasIndex(c => new { c.CompanyId, c.CustomerId }).HasDatabaseName("IX_Contacts_CompanyId_CustomerId");
        builder.HasOne(c => c.Customer).WithMany(c => c.Contacts).HasForeignKey(c => c.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.Property(l => l.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(l => l.LastName).HasMaxLength(100);
        builder.Property(l => l.EstimatedValue).HasPrecision(18, 2);

        builder.HasIndex(l => new { l.CompanyId, l.Status, l.Score }).HasDatabaseName("IX_Leads_CompanyId_Status_Score");
        builder.HasIndex(l => new { l.CompanyId, l.OwnerUserId }).HasDatabaseName("IX_Leads_CompanyId_OwnerUserId");
    }
}