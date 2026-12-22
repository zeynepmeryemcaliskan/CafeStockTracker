namespace CafeStockTracker.Forms
{
    partial class SaleForm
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
            this.pnlWarning = new System.Windows.Forms.Panel();
            this.lblWarning = new System.Windows.Forms.Label();
            this.btnCloseWarning = new System.Windows.Forms.Button();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblProducts = new System.Windows.Forms.Label();
            this.flpCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblCart = new System.Windows.Forms.Label();
            this.lblCartCount = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.btnIncrease = new System.Windows.Forms.Button();
            this.btnDecrease = new System.Windows.Forms.Button();
            this.btnRemoveLine = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.pnlTotal = new CafeStockTracker.Forms.RoundedPanel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnComplete = new System.Windows.Forms.Button();
            this.lblLastSale = new CafeStockTracker.Forms.StatusPill();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlWarning.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.SuspendLayout();
            //
            // headerBand
            //
            this.headerBand.Title = "Sales";
            this.headerBand.Icon = CafeStockTracker.Forms.IconType.Cart;
            //
            // pnlWarning (critical stock banner, hidden until the event fires)
            //
            this.pnlWarning.BackColor = Theme.RedLight;
            this.pnlWarning.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWarning.Height = 48;
            this.pnlWarning.Visible = false;
            this.pnlWarning.Controls.Add(this.lblWarning);
            this.pnlWarning.Controls.Add(this.btnCloseWarning);
            this.pnlWarning.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlWarning_Paint);
            this.lblWarning.BackColor = System.Drawing.Color.Transparent;
            this.lblWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWarning.Font = Theme.BoldFont;
            this.lblWarning.ForeColor = Theme.Red;
            this.lblWarning.Padding = new System.Windows.Forms.Padding(52, 0, 0, 0);
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCloseWarning.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCloseWarning.Width = 48;
            this.btnCloseWarning.Text = "✕";
            Theme.StyleButton(this.btnCloseWarning, Theme.RedLight);
            this.btnCloseWarning.ForeColor = Theme.Red;
            this.btnCloseWarning.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(248, 215, 211);
            this.btnCloseWarning.Click += new System.EventHandler(this.btnCloseWarning_Click);
            this.toolTip1.SetToolTip(this.btnCloseWarning, "Hide warning");
            //
            // pnlRight (cart side)
            //
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Width = 420;
            this.pnlRight.BackColor = Theme.Card;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            this.pnlRight.Controls.Add(this.lblEmpty);
            this.pnlRight.Controls.Add(this.lblCart);
            this.pnlRight.Controls.Add(this.lblCartCount);
            this.pnlRight.Controls.Add(this.dgvCart);
            this.pnlRight.Controls.Add(this.btnIncrease);
            this.pnlRight.Controls.Add(this.btnDecrease);
            this.pnlRight.Controls.Add(this.btnRemoveLine);
            this.pnlRight.Controls.Add(this.btnClearCart);
            this.pnlRight.Controls.Add(this.pnlTotal);
            this.pnlRight.Controls.Add(this.btnComplete);
            this.pnlRight.Controls.Add(this.lblLastSale);

            this.lblCart.Font = Theme.Title;
            this.lblCart.ForeColor = Theme.Espresso;
            this.lblCart.Location = new System.Drawing.Point(18, 14);
            this.lblCart.Size = new System.Drawing.Size(200, 34);
            this.lblCart.Text = "Cart";
            this.lblCartCount.ForeColor = Theme.TextGrey;
            this.lblCartCount.Location = new System.Drawing.Point(220, 22);
            this.lblCartCount.Size = new System.Drawing.Size(180, 22);
            this.lblCartCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCartCount.Text = "0 items";

            Theme.Grid(this.dgvCart);
            this.dgvCart.Location = new System.Drawing.Point(20, 56);
            this.dgvCart.Size = new System.Drawing.Size(380, 250);
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colProduct, this.colQty, this.colPrice, this.colLineTotal });
            this.colProduct.DataPropertyName = "ProductName";
            this.colProduct.HeaderText = "Product";
            this.colProduct.FillWeight = 150;
            this.colQty.DataPropertyName = "Quantity";
            this.colQty.HeaderText = "Qty";
            this.colQty.FillWeight = 55;
            this.colQty.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPrice.DataPropertyName = "UnitPrice";
            this.colPrice.HeaderText = "Price";
            this.colPrice.DefaultCellStyle.Format = "0.00";
            this.colPrice.FillWeight = 80;
            this.colLineTotal.DataPropertyName = "Subtotal";
            this.colLineTotal.HeaderText = "Total";
            this.colLineTotal.DefaultCellStyle.Format = "0.00";
            this.colLineTotal.DefaultCellStyle.Font = Theme.BoldFont;
            this.colLineTotal.FillWeight = 80;

            // placeholder shown on top of the empty grid
            this.lblEmpty.BackColor = Theme.Card;
            this.lblEmpty.ForeColor = Theme.TextGrey;
            this.lblEmpty.Location = new System.Drawing.Point(22, 96);
            this.lblEmpty.Size = new System.Drawing.Size(376, 200);
            this.lblEmpty.Text = "The cart is empty\n\nClick a product card on the left.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // fixed positions: the cart panel has a fixed width and the form a minimum height
            System.Windows.Forms.AnchorStyles ustSol = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnIncrease.Location = new System.Drawing.Point(20, 316);
            this.btnIncrease.Size = new System.Drawing.Size(56, 36);
            this.btnIncrease.Text = "+1";
            this.btnIncrease.Anchor = ustSol;
            Theme.StyleButton(this.btnIncrease, Theme.Coffee);
            this.btnIncrease.Click += new System.EventHandler(this.btnIncrease_Click);
            this.toolTip1.SetToolTip(this.btnIncrease, "Increase the quantity of the selected line");

            this.btnDecrease.Location = new System.Drawing.Point(82, 316);
            this.btnDecrease.Size = new System.Drawing.Size(56, 36);
            this.btnDecrease.Text = "−1";
            this.btnDecrease.Anchor = ustSol;
            Theme.StyleButton(this.btnDecrease, Theme.Coffee);
            this.btnDecrease.Click += new System.EventHandler(this.btnDecrease_Click);
            this.toolTip1.SetToolTip(this.btnDecrease, "Decrease the quantity of the selected line");

            this.btnRemoveLine.Location = new System.Drawing.Point(144, 316);
            this.btnRemoveLine.Size = new System.Drawing.Size(118, 36);
            this.btnRemoveLine.Text = "Remove Line";
            this.btnRemoveLine.Anchor = ustSol;
            Theme.SecondaryButton(this.btnRemoveLine);
            this.btnRemoveLine.Click += new System.EventHandler(this.btnRemoveLine_Click);

            this.btnClearCart.Location = new System.Drawing.Point(268, 316);
            this.btnClearCart.Size = new System.Drawing.Size(132, 36);
            this.btnClearCart.Text = "Clear Cart";
            this.btnClearCart.Anchor = ustSol;
            Theme.SecondaryButton(this.btnClearCart);
            this.btnClearCart.ForeColor = Theme.Red;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            this.pnlTotal.Location = new System.Drawing.Point(18, 364);
            this.pnlTotal.Size = new System.Drawing.Size(384, 72);
            this.pnlTotal.Fill = Theme.CaramelLight;
            this.pnlTotal.BorderColor = System.Drawing.Color.FromArgb(234, 210, 186);
            this.pnlTotal.Anchor = ustSol;
            this.pnlTotal.Controls.Add(this.lblTotalCaption);
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.lblTotalCaption.BackColor = Theme.CaramelLight;
            this.lblTotalCaption.Font = Theme.BoldFont;
            this.lblTotalCaption.ForeColor = Theme.Coffee;
            this.lblTotalCaption.Location = new System.Drawing.Point(18, 12);
            this.lblTotalCaption.Size = new System.Drawing.Size(90, 46);
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalCaption.Text = "TOTAL";
            this.lblTotal.BackColor = Theme.CaramelLight;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = Theme.Espresso;
            this.lblTotal.Location = new System.Drawing.Point(110, 12);
            this.lblTotal.Size = new System.Drawing.Size(258, 46);
            this.lblTotal.Text = "0.00 TL";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnComplete.Location = new System.Drawing.Point(20, 448);
            this.btnComplete.Size = new System.Drawing.Size(380, 56);
            this.btnComplete.Text = "Complete Sale";
            this.btnComplete.Enabled = false;
            this.btnComplete.Anchor = ustSol;
            Theme.StyleButton(this.btnComplete, Theme.Green);
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnComplete.EnabledChanged += new System.EventHandler(this.btnComplete_EnabledChanged);
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            this.lblLastSale.Location = new System.Drawing.Point(20, 516);
            this.lblLastSale.Size = new System.Drawing.Size(380, 38);
            this.lblLastSale.Anchor = ustSol;
            this.lblLastSale.BackColor = Theme.GreenLight;
            this.lblLastSale.ForeColor = Theme.Green;
            this.lblLastSale.Font = Theme.BoldFont;
            this.lblLastSale.Visible = false;
            //
            // pnlFilter: title + category chips (chips are created at run time)
            //
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Height = 62;
            this.pnlFilter.Controls.Add(this.lblProducts);
            this.pnlFilter.Controls.Add(this.flpCategories);
            this.lblProducts.Font = Theme.Title;
            this.lblProducts.ForeColor = Theme.Espresso;
            this.lblProducts.Location = new System.Drawing.Point(18, 14);
            this.lblProducts.Size = new System.Drawing.Size(110, 34);
            this.lblProducts.Text = "Products";
            this.flpCategories.Location = new System.Drawing.Point(132, 15);
            this.flpCategories.Size = new System.Drawing.Size(520, 40);
            this.flpCategories.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.flpCategories.WrapContents = false;
            //
            // product area
            //
            this.pnlProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProducts.AutoScroll = true;
            this.pnlProducts.Padding = new System.Windows.Forms.Padding(12, 0, 12, 12);
            //
            // SaleForm
            //
            Theme.Form(this);
            this.ClientSize = new System.Drawing.Size(1080, 690);
            this.MinimumSize = new System.Drawing.Size(980, 720);
            // dock order: last added = docked first
            this.Controls.Add(this.pnlProducts);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlWarning);
            this.Controls.Add(this.headerBand);
            this.Name = "SaleForm";
            this.Text = "Sales";
            this.Load += new System.EventHandler(this.SaleForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SaleForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlWarning.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private CafeStockTracker.Forms.HeaderBand headerBand;
        private System.Windows.Forms.Panel pnlWarning;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Button btnCloseWarning;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.FlowLayoutPanel flpCategories;
        private System.Windows.Forms.FlowLayoutPanel pnlProducts;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblCart;
        private System.Windows.Forms.Label lblCartCount;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Button btnIncrease;
        private System.Windows.Forms.Button btnDecrease;
        private System.Windows.Forms.Button btnRemoveLine;
        private System.Windows.Forms.Button btnClearCart;
        private CafeStockTracker.Forms.RoundedPanel pnlTotal;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnComplete;
        private CafeStockTracker.Forms.StatusPill lblLastSale;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
