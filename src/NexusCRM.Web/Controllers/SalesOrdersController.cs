using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class SalesOrdersController(ISalesOrderService soService) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var data = await soService.GetPagedAsync(search, page, 10);
        ViewBag.Search = search;
        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var so = await soService.GetByIdAsync(id);
        if (so == null) return NotFound();
        return View(so);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFromQuotation(Guid quotationId)
    {
        try
        {
            var id = await soService.CreateFromQuotationAsync(quotationId);
            TempData["SuccessMessage"] = "Sales Order berhasil dibuat dari Quotation.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Details", "Quotations", new { id = quotationId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(Guid id, SalesOrderStatus status)
    {
        await soService.UpdateStatusAsync(id, status);
        TempData["SuccessMessage"] = $"Status Sales Order diubah menjadi {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}