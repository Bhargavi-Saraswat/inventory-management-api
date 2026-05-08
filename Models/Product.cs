using System.ComponentModel.DataAnnotations;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [Range(1, 1000000)]
    public decimal Price { get; set; }

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<InventoryItem> InventoryItems { get; set; }
        = new List<InventoryItem>();
}