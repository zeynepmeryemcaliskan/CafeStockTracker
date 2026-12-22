using System;
using System.Collections.Generic;
using System.Data;
using CafeStockTracker.Models;

namespace CafeStockTracker.Data
{
    /// <summary>Read-only report queries. Date ranges are inclusive on both ends.</summary>
    public static class ReportRepo
    {
        private static void SetRange(Microsoft.Data.Sqlite.SqliteCommand cmd, DateTime start, DateTime end)
        {
            cmd.Parameters.AddWithValue("@start", Db.FormatDate(start.Date));
            cmd.Parameters.AddWithValue("@end", Db.FormatDate(end.Date.AddDays(1)));
        }

        /// <summary>Revenue and receipt count per day.</summary>
        public static List<(DateTime Day, int SaleCount, decimal Revenue)> DailyRevenue(DateTime start, DateTime end)
        {
            var list = new List<(DateTime, int, decimal)>();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT date(Date), COUNT(*), SUM(Total) FROM Sales " +
                    "WHERE Date >= @start AND Date < @end GROUP BY date(Date) ORDER BY 1";
                SetRange(cmd, start, end);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        DateTime day = DateTime.ParseExact(r.GetString(0), "yyyy-MM-dd",
                            System.Globalization.CultureInfo.InvariantCulture);
                        list.Add((day, r.GetInt32(1), Convert.ToDecimal(r.GetDouble(2))));
                    }
                }
            }
            return list;
        }

        /// <summary>Best sellers: quantity and revenue per product.</summary>
        public static DataTable BestSellers(DateTime start, DateTime end)
        {
            var dt = new DataTable();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT u.Name AS Product, SUM(d.Quantity) AS Qty, SUM(d.Quantity * d.UnitPrice) AS Revenue " +
                    "FROM SaleLines d " +
                    "JOIN Sales s ON s.Id = d.SaleId " +
                    "JOIN Products u  ON u.Id = d.ProductId " +
                    "WHERE s.Date >= @start AND s.Date < @end " +
                    "GROUP BY u.Id ORDER BY Qty DESC, Revenue DESC";
                SetRange(cmd, start, end);
                using (var r = cmd.ExecuteReader())
                {
                    dt.Load(r);
                }
            }
            return dt;
        }

        /// <summary>How much of each raw material the sales consumed.</summary>
        public static List<(string Name, Unit Unit, double Amount)> Consumption(DateTime start, DateTime end)
        {
            var list = new List<(string, Unit, double)>();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT h.Name, h.Unit, -SUM(m.Amount) FROM StockMovements m " +
                    "JOIN RawMaterials h ON h.Id = m.RawMaterialId " +
                    "WHERE m.Type = 'Sale' AND m.Date >= @start AND m.Date < @end " +
                    "GROUP BY h.Id ORDER BY h.Name";
                SetRange(cmd, start, end);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add((r.GetString(0), (Unit)Enum.Parse(typeof(Unit), r.GetString(1)), r.GetDouble(2)));
                    }
                }
            }
            return list;
        }
    }
}
