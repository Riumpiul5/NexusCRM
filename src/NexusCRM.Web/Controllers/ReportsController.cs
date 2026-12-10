using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;

namespace NexusCRM.Web.Controllers;

[Authorize(Roles = "Manager,SuperAdmin")]
public class ReportsController(IReportService reportService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var data = await reportService.GetSalesPerformanceAsync();
        return View(data);
    }
}