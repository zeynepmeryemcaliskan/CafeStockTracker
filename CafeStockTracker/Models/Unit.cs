namespace CafeStockTracker.Models
{
    /// <summary>
    /// Unit of a raw material. Stored in the database as its name (TEXT),
    /// so the table stays readable: 'Gram', 'Milliliter', 'Piece'.
    /// </summary>
    public enum Unit
    {
        Gram,
        Milliliter,
        Piece
    }

    public static class UnitExtensions
    {
        /// <summary>Short label shown next to amounts: g, ml, pcs.</summary>
        public static string Symbol(this Unit unit)
        {
            switch (unit)
            {
                case Unit.Gram: return "g";
                case Unit.Milliliter: return "ml";
                default: return "pcs";
            }
        }
    }
}
