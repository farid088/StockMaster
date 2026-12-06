using Microsoft.AspNetCore.Mvc;
using StockMaster.Dtos.Product;
using StockMaster.Services.Implementations;
using StockMaster.ViewModels.Product;

namespace StockMaster.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ProductListViewModel filters)
    {
        filters.PageNumber = Math.Max(1, filters.PageNumber);
        filters.PageSize = Math.Clamp(filters.PageSize, 1, 100);

        var products = await _productService.GetAllProducts(includeInactive: filters.IsActive == false || filters.IsActive is null);

        if (!string.IsNullOrWhiteSpace(filters.SearchName))
            products = products.Where(p => p.Name.Contains(filters.SearchName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(filters.Brand))
            products = products.Where(p => p.Brand.Contains(filters.Brand.Trim(), StringComparison.OrdinalIgnoreCase));
        if (filters.IsActive.HasValue)
            products = products.Where(p => p.IsActive == filters.IsActive.Value);
        if (filters.MinPrice.HasValue)
            products = products.Where(p => p.Price >= filters.MinPrice.Value);
        if (filters.MaxPrice.HasValue)
            products = products.Where(p => p.Price <= filters.MaxPrice.Value);
        if (string.Equals(filters.StockStatus, "InStock", StringComparison.OrdinalIgnoreCase))
            products = products.Where(p => p.Stock > 0);
        else if (string.Equals(filters.StockStatus, "OutOfStock", StringComparison.OrdinalIgnoreCase))
            products = products.Where(p => p.Stock == 0);

        products = filters.SortBy?.ToLowerInvariant() switch
        {
            "name" => products.OrderBy(p => p.Name),
            "price" => products.OrderBy(p => p.Price),
            "stock" => products.OrderBy(p => p.Stock),
            _ => products.OrderBy(p => p.Name)
        };

        filters.TotalCount = products.Count();
        filters.Products = products.Skip((filters.PageNumber - 1) * filters.PageSize).Take(filters.PageSize).ToList();
        if (filters.TotalPages > 0 && filters.PageNumber > filters.TotalPages)
        {
            filters.PageNumber = filters.TotalPages;
            filters.Products = products.Skip((filters.PageNumber - 1) * filters.PageSize).Take(filters.PageSize).ToList();
        }

        return View(filters);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateProductDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _productService.CreateProduct(dto);
            return RedirectToAction(nameof(Index));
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
        var product = await _productService.GetProductById(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetProductById(id);
        if (product is null)
            return NotFound();

        ViewBag.ProductId = id;
        return View(new UpdateProductDto
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Brand = product.Brand
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ProductId = id;
            return View(dto);
        }

        try
        {
            await _productService.UpdateProduct(id, dto);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            ViewBag.ProductId = id;
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            await _productService.DeactivateProduct(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
