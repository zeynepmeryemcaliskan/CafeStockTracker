using System;
using System.Collections.Generic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Data
{
    /// <summary>Data access for RawMaterials (raw materials) and stock entries.</summary>
    public static class RawMaterialRepo
    {
        private static RawMaterial Read(SqliteDataReader r) => new RawMaterial
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Unit = (Unit)Enum.Parse(typeof(Unit), r.GetString(2)),
            CurrentAmount = r.GetDouble(3),
            CriticalLevel = r.GetDouble(4),
        };

        public static List<RawMaterial> GetAll()
        {
            var list = new List<RawMaterial>();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name, Unit, CurrentAmount, CriticalLevel FROM RawMaterials ORDER BY Name";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Read(r));
                }
            }
            return list;
        }

        public static int Add(RawMaterial h)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO RawMaterials (Name, Unit, CurrentAmount, CriticalLevel) VALUES (@a, @b, 0, @k); " +
                    "SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@a", h.Name);
                cmd.Parameters.AddWithValue("@b", h.Unit.ToString());
                cmd.Parameters.AddWithValue("@k", h.CriticalLevel);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Changes name, unit and critical level. The stock amount only changes through movements.</summary>
        public static void Update(RawMaterial h)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE RawMaterials SET Name = @a, Unit = @b, CriticalLevel = @k WHERE Id = @id";
                cmd.Parameters.AddWithValue("@a", h.Name);
                cmd.Parameters.AddWithValue("@b", h.Unit.ToString());
                cmd.Parameters.AddWithValue("@k", h.CriticalLevel);
                cmd.Parameters.AddWithValue("@id", h.Id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>True when the raw material is used in a recipe or has stock movements.</summary>
        public static bool IsInUse(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT (SELECT COUNT(*) FROM Recipes WHERE RawMaterialId = @id) + " +
                    "       (SELECT COUNT(*) FROM StockMovements WHERE RawMaterialId = @id)";
                cmd.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void Delete(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM RawMaterials WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Stock entry: increases the amount AND writes a movement row.
        /// Both happen in one transaction — either both are saved or neither.
        /// </summary>
        public static void AddStock(int materialId, double amount, string note, DateTime? date = null)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE RawMaterials SET CurrentAmount = CurrentAmount + @m WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@m", amount);
                        cmd.Parameters.AddWithValue("@id", materialId);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Raw material not found (Id = " + materialId + ").");
                    }
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText =
                            "INSERT INTO StockMovements (RawMaterialId, Date, Amount, Type, Note) " +
                            "VALUES (@id, @t, @m, 'Entry', @a)";
                        cmd.Parameters.AddWithValue("@id", materialId);
                        cmd.Parameters.AddWithValue("@t", Db.FormatDate(date ?? DateTime.Now));
                        cmd.Parameters.AddWithValue("@m", amount);
                        cmd.Parameters.AddWithValue("@a", string.IsNullOrWhiteSpace(note) ? (object)DBNull.Value : note);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Last movements of one raw material, newest first.</summary>
        public static System.Data.DataTable Movements(int materialId)
        {
            var dt = new System.Data.DataTable();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Date, CASE Type WHEN 'Entry' THEN 'Stock entry' ELSE 'Sale' END AS Type, " +
                    "       Amount, IFNULL(Note, IFNULL('Sale #' || SaleId, '')) AS Note " +
                    "FROM StockMovements WHERE RawMaterialId = @id ORDER BY Date DESC, Id DESC LIMIT 50";
                cmd.Parameters.AddWithValue("@id", materialId);
                using (var r = cmd.ExecuteReader())
                {
                    dt.Load(r);
                }
            }
            return dt;
        }
    }
}
