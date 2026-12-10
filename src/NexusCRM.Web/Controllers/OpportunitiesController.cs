using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Web.Models.Opportunity;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class OpportunitiesController(IOpportunityService opportunityService, ICustomerService customerService) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index()
    {
        var board = await opportunityService.GetKanbanBoardAsync();
        var customers = await customerService.GetAllForDropdownAsync();

        var model = new OpportunityKanbanViewModel
        {
            Board = board,
            Customers = customers
        };
        return View(model);
    }

        [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOpportunityViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        // Validasi tambahan: Cegah Guid kosong masuk ke database
        if (model.CustomerId == Guid.Empty || model.PipelineStageId == Guid.Empty)
            return BadRequest(new { success = false, errors = new[] { "Customer dan Tahapan (Stage) wajib dipilih dengan benar." } });

        try
        {
            await opportunityService.CreateAsync(new CreateOpportunityDto
            {
                Name = model.Name,
                CustomerId = model.CustomerId,
                PipelineStageId = model.PipelineStageId,
                Amount = model.Amount,
                ExpectedCloseDate = model.ExpectedCloseDate
            });
            TempData["SuccessMessage"] = "Peluang berhasil ditambahkan.";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            // Tampilkan pesan Inner Exception agar ketahuan error database aslinya
            var innerMsg = ex.InnerException != null ? ex.InnerException.Message : "";
            return BadRequest(new { success = false, errors = new[] { ex.Message + " | " + innerMsg } });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var opp = await opportunityService.GetByIdAsync(id);
        if (opp == null) return NotFound();

        var model = new EditOpportunityViewModel
        {
            Id = opp.Id,
            Name = opp.Name,
            Amount = opp.Amount,
            ExpectedCloseDate = opp.ExpectedCloseDate
        };
        return PartialView("_EditModal", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditOpportunityViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        try
        {
            await opportunityService.UpdateAsync(new UpdateOpportunityDto
            {
                Id = model.Id,
                Name = model.Name,
                Amount = model.Amount,
                ExpectedCloseDate = model.ExpectedCloseDate
            });
            TempData["SuccessMessage"] = "Peluang berhasil diperbarui.";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { ex.Message } });
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStage([FromBody] UpdateStageRequest request)
    {
        try
        {
            await opportunityService.UpdateStageAsync(request.OpportunityId, request.NewStageId);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await opportunityService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Peluang berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

// DTO Khusus untuk request AJAX Drag & Drop
public class UpdateStageRequest
{
    public Guid OpportunityId { get; set; }
    public Guid NewStageId { get; set; }
}