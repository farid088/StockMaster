using System.ComponentModel.DataAnnotations;

namespace StockMaster.Dtos.Product
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }=null!; 

        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        public string Brand { get; set; }=null!;
    }
}
