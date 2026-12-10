using PpeOrdersIvanovo.Helpers;

namespace PpeOrdersIvanovo.Models
{
    internal class CatalogProduct
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Composition { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public byte[]? ImageData { get; set; }
        public decimal BasePrice { get; set; }
        public long TotalStock { get; set; }
        public int DiscountPercent { get; set; }

        public decimal FinalPrice
        {
            get { return PriceCalculator.CalculatePrice(BasePrice, DiscountPercent); }
        }

        public string Availability
        {
            get
            {
                if (TotalStock > 5)
                    return "много";

                return "мало";
            }
        }
    }
}
