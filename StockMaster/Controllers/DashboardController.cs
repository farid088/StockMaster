using Microsoft.AspNetCore.Mvc;
using StockMaster.Services;
using StockMaster.Services.Implementations;

namespace StockMaster.Controllers;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = await _dashboardService.GetDashboardData();

        return View(dashboard);
    }
}