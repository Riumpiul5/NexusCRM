using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Domain.Enums;
using NexusCRM.Web.Models.Lead;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class LeadsController(ILeadService leadService) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? search, LeadStatus? status, int page = 1, int pageSize = 10)
    {
        var data = await leadService.GetPagedAsync(search, status, page, pageSize);
        var sources = await leadService.GetLeadSourcesAsync();

        var model = new LeadListViewModel
        {
            Data = data,
            Search = search,
            Status = status,
            LeadSources = sources
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateLeadViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        try
        {
            await leadService.CreateAsync(new Application.Common.Models.CreateLeadDto
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                CompanyName = model.CompanyName,
                JobTitle = model.JobTitle,
                Email = model.Email,
                Phone = model.Phone,
                LeadSourceId = model.LeadSourceId,
                EstimatedValue = model.EstimatedValue,
                Notes = model.Notes
            });
            TempData["SuccessMessage"] = "Lead berhasil ditambahkan.";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { ex.Message } });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var lead = await leadService.GetByIdAsync(id);
        if (lead == null) return NotFound();

        var sources = await leadService.GetLeadSourcesAsync();
        ViewBag.LeadSources = sources;

        var model = new EditLeadViewModel
        {
            Id = lead.Id,
            FirstName = lead.FullName.Split(' ').FirstOrDefault() ?? "",
            LastName = lead.FullName.Contains(' ') ? lead.FullName.Substring(lead.FullName.IndexOf(' ') + 1) : "",
            CompanyName = lead.CompanyName,
            Email = lead.Email,
            Phone = lead.Phone,
            LeadSourceId = lead.LeadSourceId,
            EstimatedValue = lead.EstimatedValue,
            Status = lead.Status
        };
        return PartialView("_EditModal", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditLeadViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        try
        {
            await leadService.UpdateAsync(new Application.Common.Models.UpdateLeadDto
            {
                Id = model.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                CompanyName = model.CompanyName,
                JobTitle = model.JobTitle,
                Email = model.Email,
                Phone = model.Phone,
                LeadSourceId = model.LeadSourceId,
                EstimatedValue = model.EstimatedValue,
                Status = model.Status,
                Notes = model.Notes
            });
            TempData["SuccessMessage"] = "Lead berhasil diperbarui.";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { ex.Message } });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Convert(Guid id)
    {
        var lead = await leadService.GetByIdAsync(id);
        if (lead == null) return NotFound();
        return PartialView("_ConvertModal", lead);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Convert(Guid id, IFormCollection form)
    {
        try
        {
            await leadService.ConvertToCustomerAsync(id);
            TempData["SuccessMessage"] = "Lead berhasil dikonversi menjadi Customer & Opportunity!";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { ex.Message } });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await leadService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Lead berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}