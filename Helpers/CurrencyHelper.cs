namespace ApartmentBillingSystem.Helpers
{
    public static class CurrencyHelper
    {
        public const string CurrencySymbol = "RWF";
        public const string CurrencyCode = "RWF";

        /// <summary>
        /// Formats a decimal amount as Rwandan Franc (RWF)
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <param name="showSymbol">Whether to show the currency symbol</param>
        /// <returns>Formatted currency string</returns>
        public static string FormatRWF(decimal amount, bool showSymbol = true)
        {
            if (showSymbol)
            {
                // Format: RWF 1,234,567.89
                return $"{CurrencySymbol} {amount:N2}";
            }
            return amount.ToString("N2");
        }

        /// <summary>
        /// Formats a decimal amount with RWF symbol and thousand separators
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            return FormatRWF(amount, true);
        }

        /// <summary>
        /// Formats a nullable decimal amount
        /// </summary>
        public static string FormatCurrency(decimal? amount)
        {
            return amount.HasValue ? FormatRWF(amount.Value) : FormatRWF(0);
        }
    }
}

