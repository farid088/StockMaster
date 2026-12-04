using StockMaster.Models.Entities;

namespace StockMaster.Storage
{
    public class InMemoryDatabase
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Sale> Sales { get; set; } = new();
    }
}
