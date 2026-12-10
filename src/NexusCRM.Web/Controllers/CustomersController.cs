using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Web.Models.Customer;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class CustomersController(ICustomerService customerService) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        var data = await customerService.GetPagedAsync(search, page, pageSize);
        var model = new CustomerListViewModel
        {
            Data = data,
            Search = search
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCustomerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        try
        {
            await customerService.CreateAsync(new CreateCustomerDto
            {
                Name = model.Name,
                Code = model.Code,
                Email = model.Email,
                Phone = model.Phone,
                Industry = model.Industry,
                Address = model.Address,
                City = model.City,
                Country = model.Country
            });

            TempData["SuccessMessage"] = $"Customer '{model.Name}' berhasil ditambahkan.";
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { "Gagal menyimpan: " + ex.Message } });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var customer = await customerService.GetByIdAsync(id);
        if (customer == null) return NotFound();

        var model = new EditCustomerViewModel
        {
            Id = customer.Id,
            Name = customer.Name,
            Code = customer.Code,
            Email = customer.Email,
            Phone = customer.Phone,
            Industry = customer.Industry,
            Address = customer.Address,
            City = customer.City,
            Country = customer.Country,
            Status = customer.Status
        };
        return PartialView("_EditModal", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditCustomerViewModel model) // Parameter Guid id dihapus
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        try
        {
            await customerService.UpdateAsync(new UpdateCustomerDto
            {
                Id = model.Id, // Id diambil dari hidden input di form
                Name = model.Name,
                Code = model.Code,
                Email = model.Email,
                Phone = model.Phone,
                Industry = model.Industry,
                Address = model.Address,
                City = model.City,
                Country = model.Country,
                Status = model.Status // Pastikan Status terkirim
            });

            TempData["SuccessMessage"] = $"Customer '{model.Name}' berhasil diperbarui.";
            return Ok(new { success = true });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { success = false, errors = new[] { "Data customer tidak ditemukan." } });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, errors = new[] { "Gagal menyimpan: " + ex.Message } });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await customerService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Customer berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}