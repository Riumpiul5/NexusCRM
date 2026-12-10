using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Entities.Identity;

namespace NexusCRM.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<NexusCrmDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        // 1. Seed Roles
        string[] roles = { "SuperAdmin", "Manager", "SalesRepresentative", "SupportAgent" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        // 2. Seed SuperAdmin
        var superAdminEmail = "superadmin@nexuscrm.com";
        if (await userManager.FindByEmailAsync(superAdminEmail) == null)
        {
            var superAdmin = new ApplicationUser
            {
                UserName = superAdminEmail,
                Email = superAdminEmail,
                FullName = "Super Administrator",
                EmailConfirmed = true,
                CompanyId = null // SuperAdmin lintas tenant
            };
            await userManager.CreateAsync(superAdmin, "Admin123!");
            await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
        }

        // 3. Seed Demo Company & Manager
        Company company;
        if (!await context.Companies.AnyAsync())
        {
            company = new Company
            {
                Name = "Acme Corporation",
                Slug = "acme-corp",
                Email = "info@acmecorp.com",
                Currency = "IDR",
                TimeZone = "Asia/Jakarta"
            };
            context.Companies.Add(company);
            await context.SaveChangesAsync();

            var managerEmail = "manager@acmecorp.com";
            var manager = new ApplicationUser
            {
                UserName = managerEmail,
                Email = managerEmail,
                FullName = "Budi Manager",
                EmailConfirmed = true,
                CompanyId = company.Id
            };
            await userManager.CreateAsync(manager, "Manager123!");
            await userManager.AddToRoleAsync(manager, "Manager");

            // Seed Pipeline Stages
            context.PipelineStages.AddRange(
                new PipelineStage { CompanyId = company.Id, Name = "Prospecting", Order = 1, Probability = 20 },
                new PipelineStage { CompanyId = company.Id, Name = "Qualification", Order = 2, Probability = 40 },
                new PipelineStage { CompanyId = company.Id, Name = "Proposal", Order = 3, Probability = 60 },
                new PipelineStage { CompanyId = company.Id, Name = "Negotiation", Order = 4, Probability = 80 },
                new PipelineStage { CompanyId = company.Id, Name = "Closed Won", Order = 5, Probability = 100, IsWon = true },
                new PipelineStage { CompanyId = company.Id, Name = "Closed Lost", Order = 6, Probability = 0, IsLost = true }
            );

            // Seed Lead Sources
            context.LeadSources.AddRange(
                new LeadSource { CompanyId = company.Id, Name = "Website" },
                new LeadSource { CompanyId = company.Id, Name = "Referral" },
                new LeadSource { CompanyId = company.Id, Name = "Cold Call" }
            );

            // Seed Demo Customers
            context.Customers.Add(new Customer
            {
                CompanyId = company.Id,
                Name = "PT Maju Jaya",
                Code = "CUST-001",
                Industry = "Retail",
                Email = "contact@majujaya.com",
                Status = Domain.Enums.CustomerStatus.Active
            });

            await context.SaveChangesAsync();
        }
        else
        {
            company = await context.Companies.FirstAsync();
        }

                // 6. Seed Demo Leads & Opportunities (Agar Dashboard ada isinya)
        if (!await context.Leads.AnyAsync(l => l.CompanyId == company.Id))
        {
            var managerUser = await userManager.FindByEmailAsync("manager@acmecorp.com");
            var customer = await context.Customers.FirstOrDefaultAsync(c => c.CompanyId == company.Id);
            var stages = await context.PipelineStages.Where(s => s.CompanyId == company.Id).OrderBy(s => s.Order).ToListAsync();
            var sources = await context.LeadSources.Where(s => s.CompanyId == company.Id).ToListAsync();

            if (managerUser != null && customer != null && stages.Any())
            {
                // Buat 5 Leads
                for (int i = 1; i <= 5; i++)
                {
                    context.Leads.Add(new Lead
                    {
                        CompanyId = company.Id,
                        FirstName = $"Prospek {i}",
                        CompanyName = $"PT Prospek {i}",
                        Email = $"prospek{i}@mail.com",
                        Phone = "08123456789",
                        EstimatedValue = 10000000 * i,
                        Score = 80,
                        Rating = Domain.Enums.LeadRating.Hot,
                        Status = Domain.Enums.LeadStatus.New,
                        LeadSourceId = sources.FirstOrDefault()?.Id,
                        OwnerUserId = managerUser.Id
                    });
                }

                // Buat 3 Opportunities (1 Open, 1 Won, 1 Lost)
                context.Opportunities.AddRange(
                    new Opportunity
                    {
                        CompanyId = company.Id,
                        CustomerId = customer.Id,
                        PipelineStageId = stages[1].Id, // Qualification
                        Name = "Pengadaan Laptop",
                        Amount = 15000000,
                        Status = Domain.Enums.OpportunityStatus.Open,
                        OwnerUserId = managerUser.Id,
                        ExpectedCloseDate = DateTime.UtcNow.AddDays(14)
                    },
                    new Opportunity
                    {
                        CompanyId = company.Id,
                        CustomerId = customer.Id,
                        PipelineStageId = stages.First(s => s.IsWon).Id,
                        Name = "Lisensi Software Tahunan",
                        Amount = 50000000,
                        Status = Domain.Enums.OpportunityStatus.Won,
                        OwnerUserId = managerUser.Id,
                        ClosedAt = DateTime.UtcNow.AddDays(-5), // Ditutup 5 hari lalu
                        ExpectedCloseDate = DateTime.UtcNow.AddDays(-5)
                    },
                    new Opportunity
                    {
                        CompanyId = company.Id,
                        CustomerId = customer.Id,
                        PipelineStageId = stages.First(s => s.IsLost).Id,
                        Name = "Konsultasi IT",
                        Amount = 5000000,
                        Status = Domain.Enums.OpportunityStatus.Lost,
                        OwnerUserId = managerUser.Id,
                        ClosedAt = DateTime.UtcNow.AddDays(-2), // Ditutup 2 hari lalu
                        ExpectedCloseDate = DateTime.UtcNow.AddDays(-2)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}