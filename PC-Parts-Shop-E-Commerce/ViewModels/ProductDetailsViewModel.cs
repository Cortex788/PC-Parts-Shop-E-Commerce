namespace PC_Parts_Shop_E_Commerce.ModelsViews
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageURL { get; set; } = null!;
        public Dictionary<string, string> Specifications { get; set; } = new();
    }
}
