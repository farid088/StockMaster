using StockMaster.Dtos.Sale;

namespace StockMaster.Services.Implementations;

public interface ISaleService
{
    Task<SaleResponseDto> CreateSale(CreateSaleDto dto);
    Task<IEnumerable<SaleResponseDto>> GetAllSales();
    Task<SaleResponseDto?> GetSaleById(int id);
    Task<bool> CancelSale(int id);
}
