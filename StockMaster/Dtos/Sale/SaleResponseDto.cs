using StockMaster.Models.Enums;

namespace StockMaster.Dtos.Sale
{

    public class SaleResponseDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime SaleDate { get; set; }
        public string CustomerName { get; set; }
        public SaleStatus SaleStatus { get; set; }
    }
}
