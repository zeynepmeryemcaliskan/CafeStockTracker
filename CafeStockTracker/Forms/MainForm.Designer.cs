namespace CafeStockTracker.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerBand = new CafeStockTracker.Forms.HeaderBand();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.kpiRevenue = new CafeStockTracker.Forms.KpiLabel();
            this.kpiSales = new CafeStockTracker.Forms.KpiLabel();
            this.kpiCritical = new CafeStockTracker.Forms.KpiLabel();
            this.lblMenu = new System.Windows.Forms.Label();
            this.btnSale = new CafeStockTracker.Forms.CardButton();
            this.btnProducts = new CafeStockTracker.Forms.CardButton();
            this.btnStock = new CafeStockTracker.Forms.CardButton();
            this.btnReports = new CafeStockTracker.Forms.CardButton();
            this.lblCritical = new CafeStockTracker.Forms.StatusPill();
            this.lblPermission = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.headerBand.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            //
            // headerBand (header: name, role, date; logout on the right)
            //
            this.headerBand.Icon = CafeStockTracker.Forms.IconType.User;
            this.headerBand.Title = "Welcome";
            this.headerBand.Width = 760;   // final width first: the right anchor keeps the distance measured now
            this.headerBand.Controls.Add(this.btnLogout);
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.Location = new System.Drawing.Point(612, 18);
            this.btnLogout.Size = new System.Drawing.Size(130, 34);
            this.btnLogout.Text = "Log Out";
            Theme.StyleButton(this.btnLogout, Theme.Red);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.toolTip1.SetToolTip(this.btnLogout, "Back to the login screen");
            //
            // pnlSummary: today's numbers (only for users who can see reports)
            //
            this.pnlSummary.Location = new System.Drawing.Point(28, 90);
            this.pnlSummary.Size = new System.Drawing.Size(704, 76);
            this.pnlSummary.Controls.Add(this.kpiRevenue);
            this.pnlSummary.Controls.Add(this.kpiSales);
            this.pnlSummary.Controls.Add(this.kpiCritical);
            this.kpiRevenue.Location = new System.Drawing.Point(0, 0);
            this.kpiRevenue.Size = new System.Drawing.Size(226, 74);
            this.kpiRevenue.Accent = Theme.Green;
            this.kpiRevenue.Icon = CafeStockTracker.Forms.IconType.Chart;
            this.kpiRevenue.Text = "Today's revenue\n–";
            this.kpiSales.Location = new System.Drawing.Point(239, 0);
            this.kpiSales.Size = new System.Drawing.Size(226, 74);
            this.kpiSales.Accent = Theme.Caramel;
            this.kpiSales.Icon = CafeStockTracker.Forms.IconType.Cart;
            this.kpiSales.Text = "Today's sales\n–";
            this.kpiCritical.Location = new System.Drawing.Point(478, 0);
            this.kpiCritical.Size = new System.Drawing.Size(226, 74);
            this.kpiCritical.Accent = Theme.Red;
            this.kpiCritical.Icon = CafeStockTracker.Forms.IconType.Warning;
            this.kpiCritical.Text = "Critical materials\n–";
            //
            // lblMenu
            //
            this.lblMenu.Font = Theme.BoldFont;
            this.lblMenu.ForeColor = Theme.TextGrey;
            this.lblMenu.Location = new System.Drawing.Point(30, 180);
            this.lblMenu.Size = new System.Drawing.Size(400, 22);
            this.lblMenu.Text = "WHAT WOULD YOU LIKE TO DO?";
            //
            // menu cards (2 x 2)
            //
            this.btnSale.Filled = true;
            this.btnSale.Location = new System.Drawing.Point(26, 206);
            this.btnSale.Size = new System.Drawing.Size(354, 116);
            this.btnSale.Text = "Sales";
            this.btnSale.Subtitle = "Pick products, fill the cart, complete the sale";
            this.btnSale.Icon = CafeStockTracker.Forms.IconType.Cart;
            this.btnSale.Accent = Theme.Green;
            this.btnSale.TitleFont = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnSale.TabIndex = 0;
            this.btnSale.Click += new System.EventHandler(this.btnSale_Click);

            this.btnProducts.Filled = true;
            this.btnProducts.Location = new System.Drawing.Point(382, 206);
            this.btnProducts.Size = new System.Drawing.Size(354, 116);
            this.btnProducts.Text = "Products & Recipes";
            this.btnProducts.Subtitle = "Menu items, prices and recipes";
            this.btnProducts.Icon = CafeStockTracker.Forms.IconType.Recipe;
            this.btnProducts.Accent = Theme.Coffee;
            this.btnProducts.TitleFont = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnProducts.TabIndex = 1;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            this.btnStock.Filled = true;
            this.btnStock.Location = new System.Drawing.Point(26, 328);
            this.btnStock.Size = new System.Drawing.Size(354, 116);
            this.btnStock.Text = "Raw Material Stock";
            this.btnStock.Subtitle = "Stock entry, critical levels, movements";
            this.btnStock.Icon = CafeStockTracker.Forms.IconType.Box;
            this.btnStock.Accent = System.Drawing.Color.FromArgb(176, 108, 58);
            this.btnStock.TitleFont = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnStock.TabIndex = 2;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);

            this.btnReports.Filled = true;
            this.btnReports.Location = new System.Drawing.Point(382, 328);
            this.btnReports.Size = new System.Drawing.Size(354, 116);
            this.btnReports.Text = "Reports";
            this.btnReports.Subtitle = "Revenue, best sellers, consumption chart";
            this.btnReports.Icon = CafeStockTracker.Forms.IconType.Chart;
            this.btnReports.Accent = System.Drawing.Color.FromArgb(74, 90, 120);
            this.btnReports.TitleFont = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnReports.TabIndex = 3;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            //
            // lblCritical (status pill) / lblPermission
            //
            this.lblCritical.Location = new System.Drawing.Point(30, 458);
            this.lblCritical.Size = new System.Drawing.Size(702, 42);
            this.lblCritical.Font = Theme.BoldFont;
            this.lblPermission.ForeColor = Theme.TextGrey;
            this.lblPermission.Location = new System.Drawing.Point(30, 506);
            this.lblPermission.Size = new System.Drawing.Size(700, 22);
            //
            // MainForm
            //
            Theme.Form(this);
            this.ClientSize = new System.Drawing.Size(760, 534);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.btnSale);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnStock);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.lblCritical);
            this.Controls.Add(this.lblPermission);
            this.Controls.Add(this.headerBand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Cafe Stock & Recipe Tracker";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Load += new System.EventHandler(this.MainForm_Activated);
            this.headerBand.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private CafeStockTracker.Forms.HeaderBand headerBand;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlSummary;
        private CafeStockTracker.Forms.KpiLabel kpiRevenue;
        private CafeStockTracker.Forms.KpiLabel kpiSales;
        private CafeStockTracker.Forms.KpiLabel kpiCritical;
        private System.Windows.Forms.Label lblMenu;
        private CafeStockTracker.Forms.CardButton btnSale;
        private CafeStockTracker.Forms.CardButton btnProducts;
        private CafeStockTracker.Forms.CardButton btnStock;
        private CafeStockTracker.Forms.CardButton btnReports;
        private CafeStockTracker.Forms.StatusPill lblCritical;
        private System.Windows.Forms.Label lblPermission;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
