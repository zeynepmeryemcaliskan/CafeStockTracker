using System;

namespace CafeStockTracker.Models
{
    /// <summary>
    /// Thrown when a sale needs more of a raw material than the storeroom has.
    /// A custom exception carries a clear message to the screen and makes the
    /// transaction roll back, so neither the sale nor the stock change is saved.
    /// </summary>
    public class InsufficientStockException : Exception
    {
        public string RawMaterialName { get; }

        public InsufficientStockException(string materialName, double required, double current, string unit)
            : base($"Insufficient stock: {materialName} needs {required:0.##} {unit}, only {current:0.##} {unit} in stock.")
        {
            RawMaterialName = materialName;
        }
    }
}
