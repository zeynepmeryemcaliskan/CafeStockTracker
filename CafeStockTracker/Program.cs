using System;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Forms;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker
{
    internal static class Program
    {
        /// <summary>
        /// Flow: Login -> Main menu -> (Log out -> Login again) ... until the user closes.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // the course language is English: English texts and number/date formats (210.00 TL, 22/12/2026)
            // on every Windows, also on a Turkish one
            var english = new System.Globalization.CultureInfo("en-GB");
            System.Threading.Thread.CurrentThread.CurrentCulture = english;
            System.Threading.Thread.CurrentThread.CurrentUICulture = english;

            try
            {
                Db.Initialize();
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not prepare the database", ex);
                MessageBox.Show("Could not open the database:\n" + ex.Message, "Cafe Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;

                    using (var main = new MainForm(login.LoggedInUser))
                    {
                        main.ShowDialog();
                        if (!main.LoggedOut) return;   // window closed -> exit app
                    }
                }
            }
        }
    }
}
