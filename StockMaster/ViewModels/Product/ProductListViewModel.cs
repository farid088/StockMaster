using StockMaster.Dtos.Product;

namespace StockMaster.ViewModels.Product;

public class ProductListViewModel
{
    public IEnumerable<ProductResponseDto> Products { get; set; } = new List<ProductResponseDto>();

    public string? SearchName { get; set; }

    public string? Brand { get; set; }

    public bool? IsActive { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public string? StockStatus { get; set; }

    public string? SortBy { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}