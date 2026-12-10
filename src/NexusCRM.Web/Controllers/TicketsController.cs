using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;
using NexusCRM.Web.Models.Ticket;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class TicketsController(ITicketService ticketService, ICustomerService customerService) : Controller
{
    public async Task<IActionResult> Index(string? search, TicketStatus? status, int page = 1)
    {
        var data = await ticketService.GetPagedAsync(search, status, page, 10);
        ViewBag.Search = search;
        ViewBag.Status = status;
        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = await customerService.GetAllForDropdownAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTicketViewModel model)
    {
        if (!ModelState.IsValid) 
        {
            // PENTING: Muat ulang data customer jika validasi gagal
            ViewBag.Customers = await customerService.GetAllForDropdownAsync();
            return View(model); 
        }

        await ticketService.CreateAsync(new CreateTicketDto
        {
            CustomerId = model.CustomerId,
            Subject = model.Subject,
            Description = model.Description,
            Priority = model.Priority
        });
        
        TempData["SuccessMessage"] = "Tiket bantuan berhasil dibuat.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var t = await ticketService.GetByIdAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(Guid id, string body, bool isInternal = false)
    {
        if (string.IsNullOrWhiteSpace(body)) return BadRequest();
        await ticketService.AddCommentAsync(id, body, isInternal);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(Guid id, TicketStatus status)
    {
        await ticketService.UpdateStatusAsync(id, status);
        TempData["SuccessMessage"] = $"Status tiket diubah menjadi {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}