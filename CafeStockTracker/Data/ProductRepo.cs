using System;
using System.Collections.Generic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Data
{
    /// <summary>
    /// Data access for Products and their recipes (Recipes junction table).
    /// A product and its recipe are always written together in one transaction.
    /// </summary>
    public static class ProductRepo
    {
        /// <summary>Active products with their recipes (one JOIN query, no N+1).</summary>
        public static List<Product> GetAll()
        {
            var products = new Dictionary<int, Product>();
            var ordered = new List<Product>();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT u.Id, u.Name, u.Price, u.Category, r.RawMaterialId, h.Name, h.Unit, r.Amount " +
                    "FROM Products u " +
                    "LEFT JOIN Recipes r   ON r.ProductId = u.Id " +
                    "LEFT JOIN RawMaterials h ON h.Id = r.RawMaterialId " +
                    "WHERE u.Active = 1 " +
                    "ORDER BY u.Category, u.Name, h.Name";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = r.GetInt32(0);
                        if (!products.TryGetValue(id, out Product u))
                        {
                            u = new Product
                            {
                                Id = id,
                                Name = r.GetString(1),
                                Price = Convert.ToDecimal(r.GetDouble(2)),
                                Category = r.GetString(3),
                            };
                            products[id] = u;
                            ordered.Add(u);
                        }
                        if (!r.IsDBNull(4))
                        {
                            u.Recipe.Add(new RecipeItem(
                                r.GetInt32(4),
                                r.GetString(5),
                                (Unit)Enum.Parse(typeof(Unit), r.GetString(6)),
                                r.GetDouble(7)));
                        }
                    }
                }
            }
            return ordered;
        }

        /// <summary>
        /// Adds a product with its recipe. If a hidden (deleted but sold before) product has the same
        /// name, that row is shown again with the new price and recipe, because names are UNIQUE.
        /// </summary>
        public static int Add(Product u)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int id;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.Parameters.AddWithValue("@a", u.Name);
                        cmd.Parameters.AddWithValue("@f", (double)u.Price);
                        cmd.Parameters.AddWithValue("@k", u.Category);

                        cmd.CommandText = "SELECT Id FROM Products WHERE Name = @a AND Active = 0";
                        object hiddenId = cmd.ExecuteScalar();   // null = no hidden product with this name
                        if (hiddenId == null)
                        {
                            cmd.CommandText =
                                "INSERT INTO Products (Name, Price, Category) VALUES (@a, @f, @k); SELECT last_insert_rowid();";
                            id = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        else
                        {
                            id = Convert.ToInt32(hiddenId);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.CommandText =
                                "UPDATE Products SET Price = @f, Category = @k, Active = 1 WHERE Id = @id; " +
                                "DELETE FROM Recipes WHERE ProductId = @id";
                            cmd.ExecuteNonQuery();
                        }
                    }
                    WriteRecipe(conn, tx, id, u.Recipe);
                    tx.Commit();
                    return id;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Updates the product and replaces its whole recipe.</summary>
        public static void Update(Product u)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE Products SET Name = @a, Price = @f, Category = @k WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@a", u.Name);
                        cmd.Parameters.AddWithValue("@f", (double)u.Price);
                        cmd.Parameters.AddWithValue("@k", u.Category);
                        cmd.Parameters.AddWithValue("@id", u.Id);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "DELETE FROM Recipes WHERE ProductId = @id";
                        cmd.Parameters.AddWithValue("@id", u.Id);
                        cmd.ExecuteNonQuery();
                    }
                    WriteRecipe(conn, tx, u.Id, u.Recipe);
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static void WriteRecipe(SqliteConnection conn, SqliteTransaction tx, int productId, IEnumerable<RecipeItem> recipe)
        {
            foreach (RecipeItem k in recipe)
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "INSERT INTO Recipes (ProductId, RawMaterialId, Amount) VALUES (@u, @h, @m)";
                    cmd.Parameters.AddWithValue("@u", productId);
                    cmd.Parameters.AddWithValue("@h", k.RawMaterialId);
                    cmd.Parameters.AddWithValue("@m", k.Amount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// A product that was sold before is only hidden (Active = 0), so old receipts
        /// and reports keep their product names. A never-sold product is really deleted.
        /// Returns true when it was really deleted.
        /// </summary>
        public static bool Delete(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM SaleLines WHERE ProductId = @id";
                cmd.Parameters.AddWithValue("@id", id);
                bool wasSold = Convert.ToInt32(cmd.ExecuteScalar()) > 0;

                cmd.CommandText = wasSold
                    ? "UPDATE Products SET Active = 0 WHERE Id = @id"
                    : "DELETE FROM Products WHERE Id = @id";   // recipe rows go by ON DELETE CASCADE
                cmd.ExecuteNonQuery();
                return !wasSold;
            }
        }
    }
}
