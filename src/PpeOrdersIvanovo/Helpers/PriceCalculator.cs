using System;

namespace PpeOrdersIvanovo.Helpers
{
    internal static class PriceCalculator
    {
        public static decimal CalculatePrice(decimal basePrice, int discountPercent)
        {
            decimal finalPrice = basePrice * (1m - discountPercent / 100m);
            return Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero);
        }
    }
}
