using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeStockTracker.Models
{
    /// <summary>
    /// One receipt: who sold, when, and the lines (SaleLine).
    /// </summary>
    public class Sale
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int StaffId { get; set; }
        public List<SaleLine> Lines { get; } = new List<SaleLine>();

        /// <summary>Total is always computed from the lines, never typed in.</summary>
        public decimal Total => Lines.Sum(d => d.Subtotal);
    }

    /// <summary>
    /// One line of a receipt: product, quantity and the unit price AT SALE TIME
    /// (so old reports stay correct when the menu price changes later).
    /// </summary>
    public class SaleLine
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Subtotal => Quantity * UnitPrice;

        // read-only helpers for the cart grid
        public string ProductName => Product?.Name ?? "";
    }
}
