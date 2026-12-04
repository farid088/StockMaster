using System.ComponentModel.DataAnnotations;

namespace StockMaster.Dtos.Sale
{
    public class CreateSaleDto
    {
        [Required]
        public string ProductName { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public string CustomerName { get; set; }
    }
}
