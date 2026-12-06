
using StockMaster.Dtos.Product;
using StockMaster.Models.Entities;
using StockMaster.Services.Implementations;
using StockMaster.Storage;

namespace StockMaster.Services;

public class ProductService : IProductService
{
    private readonly InMemoryDatabase _database;

    public ProductService(InMemoryDatabase database)
    {
        _database = database;
    }

    private Product GetActiveProduct(int id)
    {
        var product = _database.Products.FirstOrDefault(p =>
            p.Id == id && p.IsActive);

        if (product == null)
            throw new Exception("Product not found or already deactivated!");

        return product;
    }

    private void CheckDuplicate(string name, string brand, int? excludeId = null)
    {
        bool exists = _database.Products.Any(p =>
            p.IsActive &&
            p.Id != excludeId &&
            p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase) &&
            p.Brand.Equals(brand.Trim(), StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new Exception("A product with this name and brand already exists!");
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllProducts(bool includeInactive = false)
    {
        return await Task.Run(() =>
            _database.Products
                .Where(p => includeInactive || p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    IsActive = p.IsActive
                })
                .ToList());
    }

    public async Task<ProductResponseDto?> GetProductById(int id)
    {
        return await Task.Run(() =>
        {
            var product = _database.Products.FirstOrDefault(p =>
                p.Id == id && p.IsActive);

            if (product == null)
                return null;

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                Brand = product.Brand,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsActive = product.IsActive
            };
        });
    }

    public async Task<IEnumerable<ProductResponseDto>> SearchProductsByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Search name cannot be empty!");

        return await Task.Run(() =>
            _database.Products
                .Where(p => p.IsActive &&
                    p.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    IsActive = p.IsActive
                })
                .ToList());
    }

    public async Task<ProductResponseDto> CreateProduct(CreateProductDto createProductDto)
    {
        return await Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(createProductDto.Name))
                throw new Exception("Product name is required!");

            if (string.IsNullOrWhiteSpace(createProductDto.Brand))
                throw new Exception("Product brand is required!");

            if (createProductDto.Price <= 0)
                throw new Exception("Price must be greater than zero!");

            if (createProductDto.Stock < 0)
                throw new Exception("Stock cannot be negative!");

            CheckDuplicate(createProductDto.Name, createProductDto.Brand);

            var product = new Product
            {
                Id = _database.Products.Count > 0
                    ? _database.Products.Max(p => p.Id) + 1
                    : 1,
                Name = createProductDto.Name.Trim(),
                Description = createProductDto.Description ?? string.Empty,
                Price = createProductDto.Price,
                Stock = createProductDto.Stock,
                Brand = createProductDto.Brand.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _database.Products.Add(product);

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                Brand = product.Brand,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsActive = product.IsActive
            };
        });
    }

    public async Task<bool> UpdateProduct(int id, UpdateProductDto updateProductDto)
    {
        return await Task.Run(() =>
        {
            var product = GetActiveProduct(id);

            if (string.IsNullOrWhiteSpace(updateProductDto.Name))
                throw new Exception("Product name is required!");

            if (string.IsNullOrWhiteSpace(updateProductDto.Brand))
                throw new Exception("Product brand is required!");

            if (updateProductDto.Price <= 0)
                throw new Exception("Price must be greater than zero!");

            if (updateProductDto.Stock < 0)
                throw new Exception("Stock cannot be negative!");

            CheckDuplicate(updateProductDto.Name, updateProductDto.Brand, id);

            product.Name = updateProductDto.Name.Trim();
            product.Description = updateProductDto.Description ?? string.Empty;
            product.Price = updateProductDto.Price;
            product.Stock = updateProductDto.Stock;
            product.Brand = updateProductDto.Brand.Trim();
            product.UpdatedAt = DateTime.UtcNow;

            return true;
        });
    }

    public async Task<bool> DeactivateProduct(int id)
    {
        return await Task.Run(() =>
        {
            var product = GetActiveProduct(id);

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            return true;
        });
    }

    public async Task<bool> UpdateProductPrice(int id, decimal newPrice)
    {
        if (newPrice <= 0)
            throw new Exception("Price must be greater than zero!");

        return await Task.Run(() =>
        {
            var product = GetActiveProduct(id);

            product.Price = newPrice;
            product.UpdatedAt = DateTime.UtcNow;

            return true;
        });
    }

    public async Task<bool> UpdateProductStock(int id, int newStock)
    {
        if (newStock < 0)
            throw new Exception("Stock cannot be negative!");

        return await Task.Run(() =>
        {
            var product = GetActiveProduct(id);

            product.Stock = newStock;
            product.UpdatedAt = DateTime.UtcNow;

            return true;
        });
    }

    public async Task<IEnumerable<ProductResponseDto>> FilterProductsByBrand(string brand)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new Exception("Brand cannot be empty!");

        return await Task.Run(() =>
            _database.Products
                .Where(p => p.IsActive &&
                    p.Brand.Equals(brand.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    IsActive = p.IsActive
                })
                .ToList());
    }

    public async Task<IEnumerable<ProductResponseDto>> GetActiveProducts()
    {
        return await Task.Run(() =>
            _database.Products
                .Where(p => p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    IsActive = p.IsActive
                })
                .ToList());
    }

    public async Task<IEnumerable<ProductResponseDto>> GetOutOfStockProducts()
    {
        return await Task.Run(() =>
            _database.Products
                .Where(p => p.IsActive && p.Stock == 0)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    IsActive = p.IsActive
                })
                .ToList());
    }

    public async Task<IEnumerable<ProductResponseDto>> SortProductsByPrice(bool ascending)
    {
        return await Task.Run(() =>
        {
            var products = _database.Products.Where(p => p.IsActive);

            var sortedProducts = ascending
                ? products.OrderBy(p => p.Price)
                : products.OrderByDescending(p => p.Price);

            return sortedProducts.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                Brand = p.Brand,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                IsActive = p.IsActive
            }).ToList();
        });
    }

    public async Task<IEnumerable<ProductResponseDto>> SortProductsByStock(bool ascending)
    {
        return await Task.Run(() =>
        {
            var products = _database.Products.Where(p => p.IsActive);

            var sortedProducts = ascending
                ? products.OrderBy(p => p.Stock)
                : products.OrderByDescending(p => p.Stock);

            return sortedProducts.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                Brand = p.Brand,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                IsActive = p.IsActive
            }).ToList();
        });
    }
}
