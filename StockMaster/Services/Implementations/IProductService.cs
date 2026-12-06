using StockMaster.Dtos.Product;

namespace StockMaster.Services.Implementations;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllProducts(bool includeInactive = false);
    Task<ProductResponseDto?> GetProductById(int id);
    Task<ProductResponseDto> CreateProduct(CreateProductDto createProductDto);
    Task<bool> UpdateProduct(int id, UpdateProductDto updateProductDto);
    Task<bool> DeactivateProduct(int id);
}
