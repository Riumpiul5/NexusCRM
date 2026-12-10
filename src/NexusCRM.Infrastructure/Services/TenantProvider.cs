using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class TenantProvider(IHttpContextAccessor httpContextAccessor, IServiceScopeFactory scopeFactory) : ITenantProvider
{
    public Guid? GetCompanyId()
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user == null || user.Identity?.IsAuthenticated != true) return null;

        // 1. Coba baca dari Claim (Cara Tercepat)
        var claim = user.FindFirstValue("CompanyId");
        if (Guid.TryParse(claim, out var companyId)) return companyId;

        // 2. Jika Claim kosong, ambil dari Database (sebagai Fallback)
        var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdStr, out var userId))
        {
            // Gunakan Scope baru agar tidak bentrok dengan DbContext yang sedang berjalan
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NexusCrmDbContext>();
            
            // IgnoreQueryFilters agar user tetap bisa ditemukan meski filter tenant aktif
            var dbUser = db.Users.IgnoreQueryFilters().FirstOrDefault(u => u.Id == userId);
            return dbUser?.CompanyId;
        }

        return null;
    }

    public Guid? GetUserId()
    {
        var claim = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var userId) ? userId : null;
    }
}