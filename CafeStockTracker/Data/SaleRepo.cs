using System;
using System.Collections.Generic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Data
{
    /// <summary>
    /// The heart of the project: a sale and the stock it consumes are saved in ONE
    /// transaction (Week 10/11: BeginTransaction -> Commit, or Rollback on any error).
    /// If the milk is not enough for the last latte in the cart, nothing is saved:
    /// no receipt, no receipt lines, no stock change.
    /// </summary>
    public static class SaleRepo
    {
        /// <summary>
        /// Saves the sale and decreases the stock. Returns the new sale id and the ids
        /// of the raw materials that were consumed (the caller checks them for critical level).
        /// </summary>
        public static (int SaleId, List<int> RawMaterialIds) Save(Sale sale)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    // 1) receipt header
                    int saleId;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText =
                            "INSERT INTO Sales (Date, StaffId, Total) VALUES (@t, @p, @top); " +
                            "SELECT last_insert_rowid();";
                        cmd.Parameters.AddWithValue("@t", Db.FormatDate(sale.Date));
                        cmd.Parameters.AddWithValue("@p", sale.StaffId);
                        cmd.Parameters.AddWithValue("@top", (double)sale.Total);
                        saleId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2) receipt lines + total raw material need of the whole cart
                    var need = new Dictionary<int, double>();
                    foreach (SaleLine d in sale.Lines)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "INSERT INTO SaleLines (SaleId, ProductId, Quantity, UnitPrice) VALUES (@s, @u, @a, @f)";
                            cmd.Parameters.AddWithValue("@s", saleId);
                            cmd.Parameters.AddWithValue("@u", d.Product.Id);
                            cmd.Parameters.AddWithValue("@a", d.Quantity);
                            cmd.Parameters.AddWithValue("@f", (double)d.UnitPrice);
                            cmd.ExecuteNonQuery();
                        }
                        foreach (RecipeItem k in d.Product.Recipe)
                        {
                            need.TryGetValue(k.RawMaterialId, out double previous);
                            need[k.RawMaterialId] = previous + k.Amount * d.Quantity;
                        }
                    }

                    // 3) decrease the stock and write the movements
                    foreach (var kv in need)
                    {
                        DecreaseStock(conn, tx, kv.Key, kv.Value, saleId, sale.Date);
                    }

                    tx.Commit();
                    return (saleId, new List<int>(need.Keys));
                }
                catch
                {
                    tx.Rollback();   // none of the steps above is saved
                    throw;
                }
            }
        }

        private static void DecreaseStock(SqliteConnection conn, SqliteTransaction tx, int materialId,
                                    double amount, int saleId, DateTime date)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                // the WHERE guard makes the update fail instead of going below zero
                cmd.CommandText =
                    "UPDATE RawMaterials SET CurrentAmount = CurrentAmount - @m WHERE Id = @id AND CurrentAmount >= @m";
                cmd.Parameters.AddWithValue("@m", amount);
                cmd.Parameters.AddWithValue("@id", materialId);
                if (cmd.ExecuteNonQuery() == 0)
                {
                    cmd.CommandText = "SELECT Name, CurrentAmount, Unit FROM RawMaterials WHERE Id = @id";
                    using (var r = cmd.ExecuteReader())
                    {
                        r.Read();
                        var unit = (Unit)Enum.Parse(typeof(Unit), r.GetString(2));
                        throw new InsufficientStockException(r.GetString(0), amount, r.GetDouble(1), unit.Symbol());
                    }
                }
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText =
                    "INSERT INTO StockMovements (RawMaterialId, Date, Amount, Type, SaleId) VALUES (@id, @t, @m, 'Sale', @s)";
                cmd.Parameters.AddWithValue("@id", materialId);
                cmd.Parameters.AddWithValue("@t", Db.FormatDate(date));
                cmd.Parameters.AddWithValue("@m", -amount);
                cmd.Parameters.AddWithValue("@s", saleId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
