using StockMaster.Dtos.Category;

namespace StockMaster.Services.Implementations;

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponseDto>> GetAllCategories();
    Task<CategoryResponseDto?> GetCategoryById(int id);
    Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto);
    Task<bool> UpdateCategory(int id, UpdateCategoryDto dto);
    Task<bool> DeactivateCategory(int id);
    Task<IEnumerable<CategoryResponseDto>> SearchCategoriesByName(string name);
}
