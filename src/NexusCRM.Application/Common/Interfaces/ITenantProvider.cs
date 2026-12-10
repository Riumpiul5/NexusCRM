namespace NexusCRM.Application.Common.Interfaces;

public interface ITenantProvider
{
    /// <summary>Mendapatkan CompanyId dari user yang sedang login. Null jika SuperAdmin.</summary>
    Guid? GetCompanyId();
    
    /// <summary>Mendapatkan UserId dari user yang sedang login.</summary>
    Guid? GetUserId();
}