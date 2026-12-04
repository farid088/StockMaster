namespace StockMaster.Models.Entities;

//Id
//Name
//Description
//CreatedAt
//IsActive
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
