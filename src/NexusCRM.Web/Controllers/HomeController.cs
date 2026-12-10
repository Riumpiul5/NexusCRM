using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Web.Models;

namespace NexusCRM.Web.Controllers;

[Authorize]
public class HomeController(IDashboardService dashboardService) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardData(int days = 30)
    {
        // Cek apakah user yang login adalah SalesRepresentative (Hanya lihat data sendiri)
        var isSales = User.IsInRole("SalesRepresentative");
        
        var data = await dashboardService.GetDashboardDataAsync(days, isSales);
        return Json(data);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}