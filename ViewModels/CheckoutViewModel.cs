using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pharmacy_chain.ViewModels;

public class CheckoutViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите аптеку")]
    public int PharmacyId { get; set; }

    [StringLength(500, ErrorMessage = "Максимум 500 символов")]
    public string? Comment { get; set; }

    public List<CartItemViewModel> Items { get; set; } = [];
    public decimal Total => Items.Sum(i => i.Subtotal);

    public List<SelectListItem> Pharmacies { get; set; } = [];
}
