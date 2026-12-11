namespace PpeOrdersIvanovo.Models
{
    internal class ProductSize
    {
        public int ProductItemId { get; set; }
        public int ProductId { get; set; }
        public string SizeValue { get; set; } = string.Empty;
        public int StockQuantity { get; set; }

        public string DisplayText
        {
            get
            {
                if (StockQuantity == 0)
                    return SizeValue + " — нет в наличии";

                return SizeValue + " — в наличии: " + StockQuantity;
            }
        }
    }
}
