using System.ComponentModel.DataAnnotations;

namespace Pharmacy_chain.ViewModels.Admin;

public class ManufacturerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите страну")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    public string Country { get; set; } = string.Empty;
}
