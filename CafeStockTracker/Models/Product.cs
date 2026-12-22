using System;
using System.Collections.Generic;

namespace CafeStockTracker.Models
{
    /// <summary>
    /// A menu item (Latte, Espresso ...). Its recipe is a list of RecipeItem values.
    /// Product and RawMaterial have a many-to-many relation: the database keeps it in the
    /// Recipes junction table, the program keeps it in this list.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Category { get; set; } = "";
        public List<RecipeItem> Recipe { get; } = new List<RecipeItem>();

        /// <summary>
        /// Extra feature: "how many lattes can we make with this stock?"
        /// The answer is limited by the raw material that runs out first.
        /// Returns int.MaxValue for a product without a recipe.
        /// </summary>
        public int MakeableCount(IDictionary<int, RawMaterial> stock)
        {
            int min = int.MaxValue;
            foreach (RecipeItem item in Recipe)
            {
                if (item.Amount <= 0) continue;
                double current = stock.TryGetValue(item.RawMaterialId, out RawMaterial h) ? h.CurrentAmount : 0;
                int qty = (int)Math.Floor(current / item.Amount);
                if (qty < min) min = qty;
            }
            return min;
        }

        public override string ToString() => Name;
    }
}
