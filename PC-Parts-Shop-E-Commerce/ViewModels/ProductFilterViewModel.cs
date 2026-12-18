using Microsoft.AspNetCore.Mvc.Rendering;

namespace PC_Parts_Shop_E_Commerce.ModelsViews
{
    public class ProductFilterViewModel
    {
        public string Action { get; set; } = null!;
        public string? Sort { get; set; }
        public int? BrandId { get; set; }
        public string? ProductModel { get; set; }
        public IEnumerable<SelectListItem> Brands { get; set; } = [];
        public IEnumerable<SelectListItem> ProductModels { get; set; } = [];
    }
}
