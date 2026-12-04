using StockMaster.Dtos.Category;
using StockMaster.Models.Entities;
using StockMaster.Services.Implementations;
using StockMaster.Storage;

namespace StockMaster.Services;

public class CategoryService : ICategoryService
{
    private readonly InMemoryDatabase _database;

    public CategoryService(InMemoryDatabase database)
    {
        _database = database;
    }

    private Category GetActiveCategory(int id)
    {
        var category = _database.Categories
            .FirstOrDefault(c => c.Id == id && c.IsActive);

        if (category == null)
            throw new Exception("Category not found or already deactivated!");

        return category;
    }

    private void CheckDuplicate(string name, int? excludeId = null)
    {
        bool exists = _database.Categories.Any(c =>
            c.IsActive &&
            c.Id != excludeId &&
            c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new Exception("A category with this name already exists!");
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllCategories()
    {
        return await Task.Run(() =>
            _database.Categories
                .Where(c => c.IsActive)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive
                })
                .ToList());
    }

    public async Task<CategoryResponseDto?> GetCategoryById(int id)
    {
        return await Task.Run(() =>
        {
            var category = _database.Categories
                .FirstOrDefault(c => c.Id == id && c.IsActive);

            if (category == null)
                return null;

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                IsActive = category.IsActive
            };
        });
    }

    public async Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto)
    {
        return await Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Category name is required!");

            CheckDuplicate(dto.Name);

            var category = new Category
            {
                Id = _database.Categories.Count > 0
                    ? _database.Categories.Max(c => c.Id) + 1
                    : 1,
                Name = dto.Name.Trim(),
                Description = dto.Description ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _database.Categories.Add(category);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                IsActive = category.IsActive
            };
        });
    }

    public async Task<bool> UpdateCategory(int id, UpdateCategoryDto dto)
    {
        return await Task.Run(() =>
        {
            var category = GetActiveCategory(id);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Category name is required!");

            CheckDuplicate(dto.Name, id);

            category.Name = dto.Name.Trim();
            category.Description = dto.Description ?? string.Empty;

            return true;
        });
    }

    public async Task<bool> DeactivateCategory(int id)
    {
        return await Task.Run(() =>
        {
            var category = GetActiveCategory(id);

            category.IsActive = false;

            return true;
        });
    }

    public async Task<IEnumerable<CategoryResponseDto>> SearchCategoriesByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Search name cannot be empty!");

        return await Task.Run(() =>
            _database.Categories
                .Where(c => c.IsActive &&
                    c.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive
                })
                .ToList());
    }
}