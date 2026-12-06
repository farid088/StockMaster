using Microsoft.AspNetCore.Mvc;
using StockMaster.Dtos.Category;
using StockMaster.Services.Implementations;

namespace StockMaster.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? name)
    {
        var categories = string.IsNullOrWhiteSpace(name)
            ? await _categoryService.GetAllCategories()
            : await _categoryService.SearchCategoriesByName(name);

        ViewBag.SearchName = name;
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateCategoryDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _categoryService.CreateCategory(dto);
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
        var category = await _categoryService.GetCategoryById(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetCategoryById(id);
        if (category is null)
            return NotFound();

        ViewBag.CategoryId = id;
        return View(new UpdateCategoryDto
        {
            Name = category.Name,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = id;
            return View(dto);
        }

        try
        {
            await _categoryService.UpdateCategory(id, dto);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            ViewBag.CategoryId = id;
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            await _categoryService.DeactivateCategory(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
