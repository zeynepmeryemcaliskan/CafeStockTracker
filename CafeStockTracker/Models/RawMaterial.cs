namespace CafeStockTracker.Models
{
    /// <summary>
    /// A raw material in the storeroom: coffee beans, milk, cups ...
    /// </summary>
    public class RawMaterial
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public Unit Unit { get; set; }
        public double CurrentAmount { get; set; }
        public double CriticalLevel { get; set; }

        /// <summary>True when the stock is at or below the critical level.</summary>
        public bool IsCritical => CurrentAmount <= CriticalLevel;

        public override string ToString() => $"{Name} ({Unit.Symbol()})";
    }
}
