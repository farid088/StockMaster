using StockMaster.Models.Enums;

namespace StockMaster.Models.Entities;
public class Sale
{
    public int Id { get; set; }
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime SaleDate { get; set; }
    public string CustomerName { get; set; } = null!;
    public SaleStatus SaleStatus { get; set; } = SaleStatus.Pending;

}
