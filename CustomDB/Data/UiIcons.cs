using System;

namespace CustomDB.Data
{
    /// <summary>
    /// Formlarda ve magaza ekraninda kullanilan ikon/emoji eslesmeleri.
    /// </summary>
    public static class UiIcons
    {
        public static string ForTable(string tableName)
        {
            switch ((tableName ?? string.Empty).ToUpperInvariant())
            {
                case "COUNTRIES": return "🌍";
                case "CITIES": return "🏙️";
                case "TOWNS": return "🏘️";
                case "DISTRICTS": return "📍";
                case "USERS": return "👤";
                case "ADDRESS": return "🏠";
                case "ITEMS": return "🎭";
                case "SUPPLIERS": return "🏭";
                case "ORDERS": return "🧾";
                case "ORDERDETAILS": return "📋";
                case "PAYMENTS": return "💳";
                case "INVOICES": return "🧮";
                case "INVOICEDETAILS": return "📑";
                case "ITEMS_PRICE_LOG": return "💰";
                case "ITEMS_NAME_LOG": return "🏷️";
                case "SUPPLIERS_NAME_LOG": return "📝";
                default: return "📦";
            }
        }

        public static string ForCategory(string category1)
        {
            string category = (category1 ?? string.Empty).ToLowerInvariant();
            if (category.Contains("kafa")) return "🎭";
            if (category.Contains("üst")) return "🥋";
            if (category.Contains("alt")) return "👖";
            if (category.Contains("tam boy")) return "🦸";
            if (category.Contains("aksesuar")) return "⚔️";
            if (category.Contains("evcil")) return "🐾";
            return "🎁";
        }
    }
}
