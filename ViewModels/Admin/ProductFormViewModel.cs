using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pharmacy_chain.ViewModels.Admin;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(200, ErrorMessage = "Максимум 200 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Максимум 2000 символов")]
    public string? Description { get; set; }

    [StringLength(200, ErrorMessage = "Максимум 200 символов")]
    public string? ActiveIngredient { get; set; }

    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    public string? Dosage { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Введите корректную цену (от 0.01 до 999999.99)")]
    public decimal Price { get; set; }

    public bool RequiresPrescription { get; set; }
    public bool IsAvailable { get; set; } = true;

    [StringLength(500, ErrorMessage = "Максимум 500 символов")]
    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите производителя")]
    public int ManufacturerId { get; set; }

    public List<SelectListItem> Categories { get; set; } = [];
    public List<SelectListItem> Manufacturers { get; set; } = [];
}
