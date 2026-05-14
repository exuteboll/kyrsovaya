using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy_chain.Models;

namespace Pharmacy_chain.ViewModels;

public class CatalogFilterViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? ManufacturerId { get; set; }
    public bool? RequiresPrescription { get; set; }

    public PaginatedList<Product> Products { get; set; } = new([], 0, 1, 12);
    public List<SelectListItem> Categories { get; set; } = [];
    public List<SelectListItem> Manufacturers { get; set; } = [];
}
