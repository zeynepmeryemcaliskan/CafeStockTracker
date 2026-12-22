using System.Globalization;

namespace CafeStockTracker.Logic
{
    /// <summary>
    /// Habit 3 (Week 13): check input before use. TryParse never throws;
    /// it returns false for "abc". Both "65,50" and "65.50" are accepted, because on a
    /// Turkish Windows the decimal separator is a comma.
    /// </summary>
    public static class Validation
    {
        public static bool TryReadPrice(string text, out decimal price)
        {
            string clean = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(clean, NumberStyles.Number, CultureInfo.InvariantCulture, out price)
                   && price > 0 && price <= 100000;
        }
    }
}
