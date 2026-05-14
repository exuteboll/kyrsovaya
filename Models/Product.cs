namespace Pharmacy_chain.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ActiveIngredient { get; set; }
    public string? Dosage { get; set; }
    public decimal Price { get; set; }
    public bool RequiresPrescription { get; set; } = false;
    public bool IsAvailable { get; set; } = true;
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;

    public ICollection<Inventory> Inventories { get; set; } = [];
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
