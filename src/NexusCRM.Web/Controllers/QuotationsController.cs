using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class QuotationsController(IQuotationService quotationService, ICustomerService customerService, IProductService productService) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var data = await quotationService.GetPagedAsync(search, page, 10);
        ViewBag.Search = search;
        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = await customerService.GetAllForDropdownAsync();
        ViewBag.Products = await productService.GetAllActiveAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuotationDto model)
    {
        if (!ModelState.IsValid) return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        if (model.Items == null || !model.Items.Any()) return BadRequest(new { errors = new[] { "Minimal 1 item harus ditambahkan." } });

        try
        {
            var id = await quotationService.CreateAsync(new CreateQuotationDto
            {
                CustomerId = model.CustomerId,
                ValidUntil = DateTime.SpecifyKind(model.ValidUntil, DateTimeKind.Utc),
                Notes = model.Notes,
                GlobalDiscountAmount = model.GlobalDiscountAmount,
                Items = model.Items.Select(i => new CreateQuotationItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    DiscountPercent = i.DiscountPercent,
                    TaxRate = i.TaxRate
                }).ToList()
            });
            TempData["SuccessMessage"] = "Quotation berhasil dibuat.";
            return Ok(new { id });
        }
                catch (Exception ex)
        {
            // Menelusuri inner exception untuk mendapatkan pesan asli dari database
            var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return BadRequest(new { errors = new[] { innerMessage } });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var q = await quotationService.GetByIdAsync(id);
        if (q == null) return NotFound();
        return View(q);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(Guid id, QuotationStatus status)
    {
        await quotationService.UpdateStatusAsync(id, status);
        TempData["SuccessMessage"] = $"Status Quotation diubah menjadi {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}