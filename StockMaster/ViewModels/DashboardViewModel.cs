namespace StockMaster.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int InactiveProducts { get; set; }

        public int TotalCategories { get; set; }

        public int TotalSales { get; set; }
        public int CompletedSales { get; set; }
        public int CancelledSales { get; set; }

        public decimal TotalSalesAmount { get; set; }

        public int OutOfStockProducts { get; set; }
    }
}
