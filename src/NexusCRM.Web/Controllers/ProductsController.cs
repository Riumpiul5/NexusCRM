using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Web.Models.Product;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class ProductsController(IProductService productService) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        var data = await productService.GetPagedAsync(search, page, pageSize);
        ViewBag.Search = search;
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        try
        {
            await productService.CreateAsync(new CreateProductDto 
            { 
                Sku = model.Sku.ToUpper(), 
                Name = model.Name, 
                UnitPrice = model.UnitPrice, 
                TaxRate = model.TaxRate 
            });
            TempData["SuccessMessage"] = $"Produk '{model.Name}' berhasil ditambahkan.";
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
        var p = await productService.GetByIdAsync(id);
        if (p == null) return NotFound();

        var model = new UpdateProductViewModel 
        { 
            Id = p.Id, 
            Sku = p.Sku, 
            Name = p.Name, 
            UnitPrice = p.UnitPrice, 
            TaxRate = p.TaxRate, 
            IsActive = p.IsActive 
        };
        return PartialView("_EditModal", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateProductViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

        try
        {
            await productService.UpdateAsync(new UpdateProductDto 
            { 
                Id = model.Id, 
                Sku = model.Sku.ToUpper(), 
                Name = model.Name, 
                UnitPrice = model.UnitPrice, 
                TaxRate = model.TaxRate, 
                IsActive = model.IsActive 
            });
            TempData["SuccessMessage"] = $"Produk '{model.Name}' berhasil diperbarui.";
            return Ok(new { success = true });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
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
            await productService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Produk berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}