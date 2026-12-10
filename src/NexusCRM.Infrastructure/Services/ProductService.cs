using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class ProductService(NexusCrmDbContext db, ITenantProvider tenantProvider) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Sku.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new ProductDto { Id = p.Id, Sku = p.Sku, Name = p.Name, UnitPrice = p.UnitPrice, TaxRate = p.TaxRate, IsActive = p.IsActive })
            .ToListAsync(ct);

        return new PagedResult<ProductDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<List<ProductDto>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return await db.Products.AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto { Id = p.Id, Sku = p.Sku, Name = p.Name, UnitPrice = p.UnitPrice, TaxRate = p.TaxRate, IsActive = p.IsActive })
            .ToListAsync(ct);
    }

    public async Task<Guid> CreateAsync(CreateProductDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");
        var product = new Product
        {
            CompanyId = companyId,
            Sku = dto.Sku,
            Name = dto.Name,
            UnitPrice = dto.UnitPrice,
            TaxRate = dto.TaxRate,
            IsActive = true
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product.Id;
    }

    public async Task UpdateAsync(UpdateProductDto dto, CancellationToken ct = default)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == dto.Id, ct) ?? throw new KeyNotFoundException();
        p.Sku = dto.Sku;
        p.Name = dto.Name;
        p.UnitPrice = dto.UnitPrice;
        p.TaxRate = dto.TaxRate;
        p.IsActive = dto.IsActive;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new KeyNotFoundException();
        db.Products.Remove(p);
        await db.SaveChangesAsync(ct);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductDto 
            { 
                Id = p.Id, Sku = p.Sku, Name = p.Name, 
                UnitPrice = p.UnitPrice, TaxRate = p.TaxRate, IsActive = p.IsActive 
            })
            .FirstOrDefaultAsync(ct);
    }
}