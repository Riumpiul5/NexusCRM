using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NexusCRM.Domain.Entities.Identity;

namespace NexusCRM.Infrastructure.Identity;

public class ApplicationUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<Guid>>
{
    public ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        
        // Sisipkan CompanyId ke dalam cookie
        if (user.CompanyId.HasValue)
        {
            identity.AddClaim(new Claim("CompanyId", user.CompanyId.Value.ToString()));
        }
        
        // Sisipkan FullName (opsional, untuk tampilan)
        identity.AddClaim(new Claim("FullName", user.FullName ?? user.Email ?? ""));
        
        return identity;
    }
}