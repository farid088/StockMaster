using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections;

namespace StockMaster.Models.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } =null!;
    public string Description { get; set; }=null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Brand { get; set; }= null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }

}

