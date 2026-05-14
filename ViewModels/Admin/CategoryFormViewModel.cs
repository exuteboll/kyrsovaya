using System.ComponentModel.DataAnnotations;

namespace Pharmacy_chain.ViewModels.Admin;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Максимум 500 символов")]
    public string? Description { get; set; }
}
