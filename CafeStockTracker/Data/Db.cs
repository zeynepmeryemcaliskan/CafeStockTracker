using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Data
{
    /// <summary>
    /// Connection + schema. The connection string comes from App.config (habit 6).
    /// Seven tables: Staff, Products, RawMaterials, Recipes (junction table of the
    /// many-to-many Product-RawMaterial relation), Sales, SaleLines, StockMovements.
    /// </summary>
    public static class Db
    {
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        private static readonly string Cs =
            ConfigurationManager.ConnectionStrings["CafeDb"]?.ConnectionString ?? "Data Source=cafe.db";

        /// <summary>Opens a connection with foreign keys switched on.</summary>
        public static SqliteConnection Open()
        {
            var conn = new SqliteConnection(Cs);
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON";
                cmd.ExecuteNonQuery();
            }
            return conn;
        }

        public static string FormatDate(DateTime t) => t.ToString(DateFormat, CultureInfo.InvariantCulture);

        public static DateTime ParseDate(object o) =>
            DateTime.ParseExact(Convert.ToString(o), DateFormat, CultureInfo.InvariantCulture);

        private const string Schema = @"
CREATE TABLE IF NOT EXISTS Staff (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT NOT NULL UNIQUE,
    FullName      TEXT NOT NULL,
    Role          TEXT NOT NULL CHECK (Role IN ('Manager','Cashier')),
    PasswordHash  TEXT NOT NULL,
    Salt          TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS RawMaterials (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Name          TEXT NOT NULL UNIQUE,
    Unit          TEXT NOT NULL CHECK (Unit IN ('Gram','Milliliter','Piece')),
    CurrentAmount REAL NOT NULL DEFAULT 0 CHECK (CurrentAmount >= 0),
    CriticalLevel REAL NOT NULL DEFAULT 0 CHECK (CriticalLevel >= 0)
);
CREATE TABLE IF NOT EXISTS Products (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Name          TEXT NOT NULL UNIQUE,
    Price         REAL NOT NULL CHECK (Price > 0),
    Category      TEXT NOT NULL,
    Active        INTEGER NOT NULL DEFAULT 1
);
-- junction table: one product uses many raw materials, one raw material is in many products
CREATE TABLE IF NOT EXISTS Recipes (
    ProductId     INTEGER NOT NULL REFERENCES Products(Id) ON DELETE CASCADE,
    RawMaterialId INTEGER NOT NULL REFERENCES RawMaterials(Id),
    Amount        REAL NOT NULL CHECK (Amount > 0),
    PRIMARY KEY (ProductId, RawMaterialId)
);
CREATE TABLE IF NOT EXISTS Sales (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Date          TEXT NOT NULL,
    StaffId       INTEGER NOT NULL REFERENCES Staff(Id),
    Total         REAL NOT NULL
);
CREATE TABLE IF NOT EXISTS SaleLines (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId        INTEGER NOT NULL REFERENCES Sales(Id) ON DELETE CASCADE,
    ProductId     INTEGER NOT NULL REFERENCES Products(Id),
    Quantity      INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice     REAL NOT NULL
);
-- every stock change leaves a trace: + for stock entry, - for consumption by a sale
CREATE TABLE IF NOT EXISTS StockMovements (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    RawMaterialId INTEGER NOT NULL REFERENCES RawMaterials(Id),
    Date          TEXT NOT NULL,
    Amount        REAL NOT NULL,
    Type          TEXT NOT NULL CHECK (Type IN ('Entry','Sale')),
    SaleId        INTEGER REFERENCES Sales(Id),
    Note          TEXT
);";

        /// <summary>Creates the tables on first run and fills them with sample data.</summary>
        public static void Initialize()
        {
            if (ConfigurationManager.AppSettings["DemoMode"] == "true") StartNewDemoDay();

            using (var conn = Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = Schema;
                cmd.ExecuteNonQuery();

                // literal SQL: program-owned, no user input
                cmd.CommandText = "SELECT COUNT(*) FROM Staff";
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;
            }

            AddSampleData();
        }

        /// <summary>
        /// Demo mode only (App.config): the sample sales belong to the day they were created, so on the
        /// next day "Today's revenue" would be 0. If the last sale is older than today, the old file is
        /// renamed to a backup (never deleted) and Initialize creates a new one.
        /// </summary>
        private static void StartNewDemoDay()
        {
            string file = new SqliteConnectionStringBuilder(Cs).DataSource;
            if (!System.IO.File.Exists(file)) return;

            using (var conn = Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE name = 'Sales'";
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) return;   // empty file: nothing to back up
                cmd.CommandText = "SELECT MAX(Date) FROM Sales";
                object last = cmd.ExecuteScalar();
                if (last == DBNull.Value || ParseDate(last).Date >= DateTime.Today) return;
            }

            SqliteConnection.ClearAllPools();   // a pooled connection would keep the file locked
            string backup = System.IO.Path.ChangeExtension(file, null) + DateTime.Now.ToString("-yyyyMMdd-HHmmss") + ".backup.db";
            try
            {
                System.IO.File.Move(file, backup);
                Logger.Info("New demo day: old database kept as " + backup);
            }
            catch (System.IO.IOException ex)
            {
                // e.g. the app is open twice: keep working with the existing data
                Logger.Error("Could not start a new demo day", ex);
            }
        }

        private static void AddSampleData()
        {
            StaffRepo.Add("admin", "Ayşe Yılmaz", Manager.Role, "admin123");
            StaffRepo.Add("cashier", "Mehmet Demir", Cashier.Role, "cash123");

            DateTime start = DateTime.Today.AddDays(-7).AddHours(8);

            // name, unit, initial stock, critical level
            // milk: 2080 ml is left after the sample week, so ONE latte (200 ml) raises the critical stock event
            var materials = new (string Name, Unit Unit, double Stock, double Critical)[]
            {
                ("Coffee Beans",    Unit.Gram,        4000,  500),
                ("Milk",            Unit.Milliliter,  13800, 2000),
                ("Water",           Unit.Milliliter,  30000, 3000),
                ("Chocolate Sauce", Unit.Milliliter,  2000,  300),
                ("Caramel Syrup",   Unit.Milliliter,  1500,  250),
                ("Black Tea",       Unit.Gram,        1000,  150),
                ("Cookie",          Unit.Piece,       40,    10),
                ("Paper Cup",       Unit.Piece,       300,   50),
            };
            var id = new Dictionary<string, int>();
            foreach (var h in materials)
            {
                int newId = RawMaterialRepo.Add(new RawMaterial { Name = h.Name, Unit = h.Unit, CriticalLevel = h.Critical });
                RawMaterialRepo.AddStock(newId, h.Stock, "Opening stock", start);
                id[h.Name] = newId;
            }

            RecipeItem K(string name, double amount) => new RecipeItem(id[name], name, Unit.Gram, amount);

            var products = new List<Product>();
            Product U(string name, decimal price, string category, params RecipeItem[] recipe)
            {
                var u = new Product { Name = name, Price = price, Category = category };
                u.Recipe.AddRange(recipe);
                u.Id = ProductRepo.Add(u);
                products.Add(u);
                return u;
            }

            U("Espresso", 45, "Coffee", K("Coffee Beans", 18), K("Water", 30), K("Paper Cup", 1));
            U("Americano", 55, "Coffee", K("Coffee Beans", 18), K("Water", 200), K("Paper Cup", 1));
            U("Latte", 65, "Coffee", K("Coffee Beans", 18), K("Milk", 200), K("Paper Cup", 1));
            U("Cappuccino", 65, "Coffee", K("Coffee Beans", 18), K("Milk", 150), K("Paper Cup", 1));
            U("Mocha", 75, "Coffee", K("Coffee Beans", 18), K("Milk", 180), K("Chocolate Sauce", 30), K("Paper Cup", 1));
            U("Caramel Latte", 75, "Coffee", K("Coffee Beans", 18), K("Milk", 200), K("Caramel Syrup", 20), K("Paper Cup", 1));
            U("Tea", 20, "Tea", K("Black Tea", 5), K("Water", 200), K("Paper Cup", 1));
            U("Hot Chocolate", 60, "Other Drinks", K("Milk", 250), K("Chocolate Sauce", 40), K("Paper Cup", 1));
            U("Cookie", 35, "Dessert", K("Cookie", 1));

            // a week of past sales, so the report screen has something to show.
            // fixed seed -> every fresh database looks the same (repeatable demo)
            var rnd = new Random(317);
            for (int day = 6; day >= 0; day--)
            {
                int saleCount = day == 0 ? 4 : rnd.Next(6, 10);
                for (int s = 0; s < saleCount; s++)
                {
                    var sale = new Sale
                    {
                        StaffId = 2,
                        Date = DateTime.Today.AddDays(-day).AddHours(9 + s).AddMinutes(rnd.Next(60)),
                    };
                    int lineCount = rnd.Next(1, 3);
                    for (int k = 0; k < lineCount; k++)
                    {
                        Product u = products[rnd.Next(products.Count)];
                        if (sale.Lines.Exists(d => d.Product.Id == u.Id)) continue;
                        sale.Lines.Add(new SaleLine { Product = u, Quantity = rnd.Next(1, 3), UnitPrice = u.Price });
                    }
                    if (sale.Lines.Count == 0) continue;
                    try
                    {
                        SaleRepo.Save(sale);
                    }
                    catch (InsufficientStockException ex)
                    {
                        // sample data only: skip a sale that does not fit the stock
                        Logger.Info("Sample sale skipped: " + ex.Message);
                    }
                }
            }
            Logger.Info("Database created and sample data added.");
        }
    }
}
