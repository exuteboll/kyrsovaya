using System.ComponentModel.DataAnnotations;

namespace Pharmacy_chain.ViewModels.Admin;

public class InventoryEditViewModel
{
    public int Id { get; set; }
    public string PharmacyName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;

    [Range(0, 99999, ErrorMessage = "Количество от 0 до 99999")]
    public int Quantity { get; set; }
}
