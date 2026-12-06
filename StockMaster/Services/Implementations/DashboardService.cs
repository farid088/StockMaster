using StockMaster.Models.Enums;
using StockMaster.Services.Implementations;
using StockMaster.Storage;
using StockMaster.ViewModels;

namespace StockMaster.Services;

public class DashboardService : IDashboardService
{
    private readonly InMemoryDatabase _database;

    public DashboardService(InMemoryDatabase database)
    {
        _database = database;
    }

    public async Task<DashboardViewModel> GetDashboardData()
    {
        return await Task.Run(() =>
        {
            return new DashboardViewModel
            {
                TotalProducts = _database.Products.Count(),

                ActiveProducts = _database.Products.Count(p => p.IsActive),

                InactiveProducts = _database.Products.Count(p => !p.IsActive),

                TotalCategories = _database.Categories.Count(c => c.IsActive),

                TotalSales = _database.Sales.Count(),

                CompletedSales = _database.Sales.Count(s => s.SaleStatus == SaleStatus.Completed),

                CancelledSales = _database.Sales.Count(s => s.SaleStatus == SaleStatus.Cancelled),

                TotalSalesAmount = _database.Sales
                    .Where(s => s.SaleStatus == SaleStatus.Completed)
                    .Sum(s => s.TotalPrice),

                OutOfStockProducts = _database.Products
                    .Count(p => p.IsActive && p.Stock == 0)
            };
        });
    }
}