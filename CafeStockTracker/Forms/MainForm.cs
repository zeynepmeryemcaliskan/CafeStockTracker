using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// Main menu. Which buttons work depends on the user object (polymorphism):
    /// the form asks "CanManageProducts?" and does not compare role strings.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Staff _staff;

        /// <summary>True when the user pressed "Log Out" (Program shows login again).</summary>
        public bool LoggedOut { get; private set; }

        public MainForm(Staff staff)
        {
            InitializeComponent();
            _staff = staff;

            headerBand.Title = $"Welcome, {staff.FullName}";
            headerBand.Subtitle = staff.RoleName + "  ·  " +
                DateTime.Now.ToString("dddd, d MMMM yyyy", new CultureInfo("en-GB"));

            btnSale.Enabled = staff.CanSell;
            btnProducts.Enabled = staff.CanManageProducts;
            btnStock.Enabled = staff.CanManageStock;
            btnReports.Enabled = staff.CanViewReports;
            foreach (CardButton b in new[] { btnProducts, btnStock, btnReports })
                if (!b.Enabled) b.Subtitle = "Manager only";
            if (!staff.CanManageProducts)
                lblPermission.Text = "Cashier account: only the sales screen is available.";

            // today's numbers are report data: only for users who can see reports
            if (!staff.CanViewReports)
            {
                pnlSummary.Visible = false;
                int up = lblMenu.Top - pnlSummary.Top;
                foreach (Control c in new Control[] { lblMenu, btnSale, btnProducts, btnStock, btnReports, lblCritical, lblPermission })
                    c.Top -= up;
                ClientSize = new System.Drawing.Size(ClientSize.Width, ClientSize.Height - up);
            }
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            RefreshCriticalSummary();
            if (pnlSummary.Visible) RefreshToday();
        }

        private void RefreshToday()
        {
            try
            {
                var today = ReportRepo.DailyRevenue(DateTime.Today, DateTime.Today);
                kpiRevenue.Text = $"Today's revenue\n{today.Sum(g => g.Revenue):N2} TL";
                kpiSales.Text = $"Today's sales\n{today.Sum(g => g.SaleCount)} receipts";
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read today's summary", ex);
            }
            kpiRevenue.Invalidate();
            kpiSales.Invalidate();
        }

        private void RefreshCriticalSummary()
        {
            try
            {
                var criticals = RawMaterialRepo.GetAll().Where(h => h.IsCritical).ToList();
                kpiCritical.Text = $"Critical materials\n{criticals.Count}";
                kpiCritical.Accent = criticals.Count == 0 ? Theme.Green : Theme.Red;
                kpiCritical.Icon = criticals.Count == 0 ? IconType.Check : IconType.Warning;
                kpiCritical.Invalidate();
                if (criticals.Count == 0)
                {
                    lblCritical.Text = "All raw materials are at a sufficient level.";
                    lblCritical.Icon = IconType.Check;
                    lblCritical.BackColor = Theme.GreenLight;
                    lblCritical.ForeColor = Theme.Green;
                }
                else
                {
                    lblCritical.Text = "Critical stock: " + string.Join(", ", criticals.Select(h => h.Name));
                    lblCritical.Icon = IconType.Warning;
                    lblCritical.BackColor = Theme.Yellow;
                    lblCritical.ForeColor = System.Drawing.Color.FromArgb(150, 92, 8);
                }
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read the critical stock summary", ex);
                lblCritical.Text = "Could not read stock data.";
            }
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            using (var f = new SaleForm(_staff)) f.ShowDialog(this);
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using (var f = new ProductForm()) f.ShowDialog(this);
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            using (var f = new RawMaterialForm()) f.ShowDialog(this);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (var f = new ReportForm()) f.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }
    }
}
