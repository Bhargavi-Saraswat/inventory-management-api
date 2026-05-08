using System.ComponentModel.DataAnnotations;

public class InventoryItem
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(0, 100000)]
    public int Quantity { get; set; }

    [Required]
    [StringLength(100)]
    public string Warehouse { get; set; } = string.Empty;

    public DateTime LastUpdated { get; set; }
        = DateTime.UtcNow;
}