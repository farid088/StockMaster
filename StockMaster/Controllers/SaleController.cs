using Microsoft.AspNetCore.Mvc;
using StockMaster.Dtos.Sale;
using StockMaster.Models.Enums;
using StockMaster.Services.Implementations;

namespace StockMaster.Controllers;

public class SaleController : Controller
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? customerName, DateTime? startDate, DateTime? endDate, string? status, string? sortBy)
    {
        var sales = await _saleService.GetAllSales();

        if (!string.IsNullOrWhiteSpace(customerName))
            sales = sales.Where(s => s.CustomerName.Contains(customerName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (startDate.HasValue)
            sales = sales.Where(s => s.SaleDate.Date >= startDate.Value.Date);
        if (endDate.HasValue)
            sales = sales.Where(s => s.SaleDate.Date <= endDate.Value.Date);
        if (Enum.TryParse<SaleStatus>(status, true, out var saleStatus))
            sales = sales.Where(s => s.SaleStatus == saleStatus);

        sales = sortBy?.ToLowerInvariant() switch
        {
            "asc" => sales.OrderBy(s => s.TotalPrice),
            "desc" => sales.OrderByDescending(s => s.TotalPrice),
            _ => sales.OrderByDescending(s => s.SaleDate)
        };

        ViewBag.CustomerName = customerName;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.SortBy = sortBy;
        return View(sales.ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateSaleDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSaleDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var sale = await _saleService.CreateSale(dto);
            return RedirectToAction(nameof(Details), new { id = sale.Id });
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var sale = await _saleService.GetSaleById(id);
        return sale is null ? NotFound() : View(sale);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _saleService.CancelSale(id);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception exception)
        {
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
