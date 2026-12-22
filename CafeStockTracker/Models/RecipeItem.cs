namespace CafeStockTracker.Models
{
    /// <summary>
    /// One line of a recipe: "18 g coffee". Week 3-4 rule of thumb:
    /// small, fixed, value-like -> struct. A recipe line has no identity of its own;
    /// two lines with the same raw material and amount are simply equal values.
    /// readonly = once created it cannot change, so copies are always safe.
    /// </summary>
    public readonly struct RecipeItem
    {
        public int RawMaterialId { get; }
        public string RawMaterialName { get; }
        public Unit Unit { get; }
        public double Amount { get; }

        public RecipeItem(int materialId, string materialName, Unit unit, double amount)
        {
            RawMaterialId = materialId;
            RawMaterialName = materialName;
            Unit = unit;
            Amount = amount;
        }

        public override string ToString() => $"{Amount:0.##} {Unit.Symbol()} {RawMaterialName}";
    }
}
