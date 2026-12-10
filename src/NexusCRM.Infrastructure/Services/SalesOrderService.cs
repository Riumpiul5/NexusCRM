using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class SalesOrderService(NexusCrmDbContext db, ITenantProvider tenantProvider) : ISalesOrderService
{
    public async Task<PagedResult<SalesOrderDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<SalesOrder> query = db.SalesOrders.AsNoTracking().Include(s => s.Customer);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s => s.OrderNumber.ToLower().Contains(term) || s.Customer!.Name.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(s => new SalesOrderDto
            {
                Id = s.Id,
                OrderNumber = s.OrderNumber,
                CustomerName = s.Customer != null ? s.Customer.Name : "-",
                OrderDate = s.OrderDate,
                TotalAmount = s.TotalAmount,
                Status = s.Status
            }).ToListAsync(ct);

        return new PagedResult<SalesOrderDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<SalesOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var so = await db.SalesOrders.AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (so == null) return null;

        return new SalesOrderDto
        {
            Id = so.Id,
            OrderNumber = so.OrderNumber,
            CustomerName = so.Customer?.Name ?? "-",
            OrderDate = so.OrderDate,
            TotalAmount = so.TotalAmount,
            Status = so.Status,
            Items = so.Items.Select(i => new SalesOrderItemDto
            {
                Id = i.Id,
                ProductName = i.Product?.Name ?? i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }

    public async Task<Guid> CreateFromQuotationAsync(Guid quotationId, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");
        
        // Cek apakah SO untuk quotation ini sudah ada
        var existingSo = await db.SalesOrders.FirstOrDefaultAsync(s => s.QuotationId == quotationId, ct);
        if (existingSo != null) throw new InvalidOperationException("Sales Order untuk Quotation ini sudah dibuat.");

        var quotation = await db.Quotations
            .Include(q => q.Items)
            .FirstOrDefaultAsync(q => q.Id == quotationId, ct) 
            ?? throw new KeyNotFoundException("Quotation tidak ditemukan.");

        if (quotation.Status != QuotationStatus.Accepted)
            throw new InvalidOperationException("Hanya Quotation dengan status 'Accepted' yang bisa diubah menjadi Sales Order.");

        // Generate Nomor SO: SO-YYYYMM-XXXX
        var count = await db.SalesOrders.CountAsync(s => s.CompanyId == companyId, ct);
        var number = $"SO-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

        var so = new SalesOrder
        {
            CompanyId = companyId,
            CustomerId = quotation.CustomerId,
            QuotationId = quotation.Id,
            CreatedByUserId = tenantProvider.GetUserId(),
            OrderNumber = number,
            OrderDate = DateTime.UtcNow,
            Status = SalesOrderStatus.Draft,
            Subtotal = quotation.Subtotal,
            DiscountAmount = quotation.DiscountAmount,
            TaxAmount = quotation.TaxAmount,
            TotalAmount = quotation.TotalAmount
        };

        foreach (var item in quotation.Items)
        {
            so.Items.Add(new SalesOrderItem
            {
                ProductId = item.ProductId,
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                DiscountPercent = item.DiscountPercent,
                TaxRate = item.TaxRate,
                LineTotal = item.LineTotal
            });
        }

        db.SalesOrders.Add(so);
        await db.SaveChangesAsync(ct);
        return so.Id;
    }

    public async Task UpdateStatusAsync(Guid id, SalesOrderStatus status, CancellationToken ct = default)
    {
        var so = await db.SalesOrders.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new KeyNotFoundException();
        so.Status = status;
        await db.SaveChangesAsync(ct);
    }
}