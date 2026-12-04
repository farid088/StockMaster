using System.ComponentModel.DataAnnotations;

namespace StockMaster.Dtos.Category
{
    public class UpdateCategoryDto
    {
        [Required]
        public string Name { get; set; }=null!;

        public string? Description { get; set; }
    }
}
