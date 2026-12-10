using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Entities.Identity;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<NexusCrmDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        await context.Database.MigrateAsync();

        // 1. Buat Role Default
        string[] roles = { "SuperAdmin", "Manager", "SalesRepresentative", "SupportAgent" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        // 2. Buat Company Default
        var company = await context.Companies.FirstOrDefaultAsync(c => c.Slug == "nexus-demo");
        if (company == null)
        {
            company = new Company
            {
                Name = "Nexus Demo Corp",
                Slug = "nexus-demo",
                Currency = "IDR",
                TimeZone = "Asia/Jakarta"
            };
            context.Companies.Add(company);
            await context.SaveChangesAsync();
        }

        // 3. Buat User Admin Default
        var adminEmail = "admin@nexuscrm.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Super Admin",
                CompanyId = company.Id,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
            }
        }
    }
}