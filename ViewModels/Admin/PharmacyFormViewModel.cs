using System.ComponentModel.DataAnnotations;

namespace Pharmacy_chain.ViewModels.Admin;

public class PharmacyFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(200, ErrorMessage = "Максимум 200 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите адрес")]
    [StringLength(300, ErrorMessage = "Максимум 300 символов")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите телефон")]
    [StringLength(20, ErrorMessage = "Максимум 20 символов")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите часы работы")]
    [StringLength(200, ErrorMessage = "Максимум 200 символов")]
    public string WorkingHours { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsActive { get; set; } = true;
}
