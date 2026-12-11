using System;
using System.Globalization;

namespace PpeOrdersIvanovo.Helpers
{
    internal static class QuantityInput
    {
        public static bool TryGetQuantity(string text, out int quantity)
        {
            return int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out quantity)
                && quantity > 0;
        }

        public static int GetQuantity(string text)
        {
            if (!TryGetQuantity(text, out int quantity))
                throw new InvalidOperationException("Введите целое количество больше нуля, без букв и лишних символов.");

            return quantity;
        }
    }
}
