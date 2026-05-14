namespace Pharmacy_chain.Models;

public class Inventory
{
    public int Id { get; set; }
    public int Quantity { get; set; }

    public int PharmacyId { get; set; }
    public Pharmacy Pharmacy { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
