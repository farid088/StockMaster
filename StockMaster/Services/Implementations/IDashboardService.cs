using StockMaster.ViewModels;

namespace StockMaster.Services.Implementations
{
     public interface IDashboardService
        {
            Task<DashboardViewModel> GetDashboardData();
        }
    
}
