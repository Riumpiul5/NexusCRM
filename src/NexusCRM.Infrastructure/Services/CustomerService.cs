using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class CustomerService(NexusCrmDbContext db, ITenantProvider tenantProvider) : ICustomerService
{
    public async Task<PagedResult<CustomerDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term) || 
                                     (c.Code != null && c.Code.ToLower().Contains(term)) ||
                                     (c.Email != null && c.Email.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Email = c.Email,
                Phone = c.Phone,
                Industry = c.Industry,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Email = c.Email,
                Phone = c.Phone,
                Industry = c.Industry,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(CreateCustomerDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() 
            ?? throw new InvalidOperationException("Operasi ini membutuhkan konteks Company.");

        var customer = new Customer
        {
            CompanyId = companyId,
            Name = dto.Name,
            Code = dto.Code,
            Email = dto.Email,
            Phone = dto.Phone,
            Industry = dto.Industry,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            OwnerUserId = tenantProvider.GetUserId()
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
        return customer.Id;
    }

    public async Task UpdateAsync(UpdateCustomerDto dto, CancellationToken ct = default)
    {
        // Global Query Filter (Tenant) akan memastikan kita hanya bisa mengedit customer milik company kita
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == dto.Id, ct)
            ?? throw new KeyNotFoundException("Customer tidak ditemukan atau Anda tidak memiliki akses.");

        customer.Name = dto.Name;
        customer.Code = dto.Code;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Industry = dto.Industry;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.Country = dto.Country;
        customer.Status = dto.Status;

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new KeyNotFoundException("Customer tidak ditemukan.");

        db.Customers.Remove(customer); // Akan ditangkap oleh AuditLogInterceptor & diubah jadi Soft Delete
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<CustomerDto>> GetAllForDropdownAsync(CancellationToken ct = default)
    {
        return await db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerDto { Id = c.Id, Name = c.Name })
            .ToListAsync(ct);
    }
}