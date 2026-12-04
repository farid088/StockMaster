using StockMaster.Dtos.Sale;
using StockMaster.Models.Entities;
using StockMaster.Models.Enums;
using StockMaster.Services.Implementations;
using StockMaster.Storage;

namespace StockMaster.Services;

public class SaleService : ISaleService
{
    private readonly InMemoryDatabase _database;

    public SaleService(InMemoryDatabase database)
    {
        _database = database;
    }

    private Sale GetSale(int id)
    {
        var sale = _database.Sales.FirstOrDefault(s => s.Id == id);

        if (sale == null)
            throw new Exception("Sale not found!");

        return sale;
    }

    public async Task<SaleResponseDto> CreateSale(CreateSaleDto dto)
    {
        return await Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(dto.ProductName))
                throw new Exception("Product name is required!");

            if (string.IsNullOrWhiteSpace(dto.CustomerName))
                throw new Exception("Customer name is required!");

            if (dto.Quantity <= 0)
                throw new Exception("Quantity must be greater than zero!");

            if (dto.UnitPrice <= 0)
                throw new Exception("Unit price must be greater than zero!");

            var sale = new Sale
            {
                Id = _database.Sales.Count > 0
                    ? _database.Sales.Max(s => s.Id) + 1
                    : 1,

                ProductName = dto.ProductName.Trim(),
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.Quantity * dto.UnitPrice,
                CustomerName = dto.CustomerName.Trim(),
                SaleDate = DateTime.UtcNow,
                SaleStatus = SaleStatus.Completed
            };

            _database.Sales.Add(sale);

            return new SaleResponseDto
            {
                Id = sale.Id,
                ProductName = sale.ProductName,
                Quantity = sale.Quantity,
                UnitPrice = sale.UnitPrice,
                TotalPrice = sale.TotalPrice,
                SaleDate = sale.SaleDate,
                CustomerName = sale.CustomerName,
                SaleStatus = sale.SaleStatus
            };
        });
    }

    public async Task<IEnumerable<SaleResponseDto>> GetAllSales()
    {
        return await Task.Run(() =>
            _database.Sales
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductName = s.ProductName,
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    TotalPrice = s.TotalPrice,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    SaleStatus = s.SaleStatus
                })
                .ToList());
    }

    public async Task<SaleResponseDto?> GetSaleById(int id)
    {
        return await Task.Run(() =>
        {
            var sale = _database.Sales.FirstOrDefault(s => s.Id == id);

            if (sale == null)
                return null;

            return new SaleResponseDto
            {
                Id = sale.Id,
                ProductName = sale.ProductName,
                Quantity = sale.Quantity,
                UnitPrice = sale.UnitPrice,
                TotalPrice = sale.TotalPrice,
                SaleDate = sale.SaleDate,
                CustomerName = sale.CustomerName,
                SaleStatus = sale.SaleStatus
            };
        });
    }

    public async Task<bool> CancelSale(int id)
    {
        return await Task.Run(() =>
        {
            var sale = GetSale(id);

            if (sale.SaleStatus == SaleStatus.Cancelled)
                throw new Exception("Sale is already cancelled!");

            sale.SaleStatus = SaleStatus.Cancelled;

            return true;
        });
    }

    public async Task<IEnumerable<SaleResponseDto>> FilterSalesByDate(DateTime startDate, DateTime endDate)
    {
        return await Task.Run(() =>
            _database.Sales
                .Where(s => s.SaleDate.Date >= startDate.Date &&
                            s.SaleDate.Date <= endDate.Date)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductName = s.ProductName,
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    TotalPrice = s.TotalPrice,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    SaleStatus = s.SaleStatus
                })
                .ToList());
    }

    public async Task<IEnumerable<SaleResponseDto>> SortSalesByPrice(bool ascending)
    {
        return await Task.Run(() =>
        {
            var sales = ascending
                ? _database.Sales.OrderBy(s => s.TotalPrice)
                : _database.Sales.OrderByDescending(s => s.TotalPrice);

            return sales.Select(s => new SaleResponseDto
            {
                Id = s.Id,
                ProductName = s.ProductName,
                Quantity = s.Quantity,
                UnitPrice = s.UnitPrice,
                TotalPrice = s.TotalPrice,
                SaleDate = s.SaleDate,
                CustomerName = s.CustomerName,
                SaleStatus = s.SaleStatus
            }).ToList();
        });
    }

    public async Task<IEnumerable<SaleResponseDto>> GetCompletedSales()
    {
        return await Task.Run(() =>
            _database.Sales
                .Where(s => s.SaleStatus == SaleStatus.Completed)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductName = s.ProductName,
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    TotalPrice = s.TotalPrice,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    SaleStatus = s.SaleStatus
                })
                .ToList());
    }

    public async Task<IEnumerable<SaleResponseDto>> GetCancelledSales()
    {
        return await Task.Run(() =>
            _database.Sales
                .Where(s => s.SaleStatus == SaleStatus.Cancelled)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductName = s.ProductName,
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    TotalPrice = s.TotalPrice,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    SaleStatus = s.SaleStatus
                })
                .ToList());
    }

    public async Task<IEnumerable<SaleResponseDto>> SearchSalesByCustomerName(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new Exception("Customer name cannot be empty!");

        return await Task.Run(() =>
            _database.Sales
                .Where(s => s.CustomerName.Contains(
                    customerName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductName = s.ProductName,
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    TotalPrice = s.TotalPrice,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    SaleStatus = s.SaleStatus
                })
                .ToList());
    }
}
