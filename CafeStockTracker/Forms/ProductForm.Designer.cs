namespace CafeStockTracker.Forms
{
    partial class ProductForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.grpProduct = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.dgvRecipe = new System.Windows.Forms.DataGridView();
            this.cmbRawMaterial = new System.Windows.Forms.ComboBox();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.lblUnit = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.grpProduct.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Font = Theme.Title;
            this.lblTitle.ForeColor = Theme.Espresso;
            this.lblTitle.Location = new System.Drawing.Point(14, 10);
            this.lblTitle.Size = new System.Drawing.Size(500, 34);
            this.lblTitle.Text = "Products & Recipes";
            //
            // dgvProducts
            //
            Theme.Grid(this.dgvProducts);
            this.dgvProducts.Location = new System.Drawing.Point(16, 50);
            this.dgvProducts.Size = new System.Drawing.Size(430, 470);
            this.dgvProducts.Columns.Add("colName", "Product");
            this.dgvProducts.Columns.Add("colCategory", "Category");
            this.dgvProducts.Columns.Add("colPrice", "Price (TL)");
            this.dgvProducts.Columns.Add("colMakeable", "Can Make");
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            this.toolTip1.SetToolTip(this.dgvProducts, "Can make = how many of this product the current stock allows");
            //
            // grpProduct
            //
            this.grpProduct.Location = new System.Drawing.Point(462, 44);
            this.grpProduct.Size = new System.Drawing.Size(420, 476);
            this.grpProduct.Font = Theme.BoldFont;
            this.grpProduct.ForeColor = Theme.Espresso;
            this.grpProduct.Text = "New Product";
            this.grpProduct.Controls.Add(this.lblName);
            this.grpProduct.Controls.Add(this.txtName);
            this.grpProduct.Controls.Add(this.lblCategory);
            this.grpProduct.Controls.Add(this.cmbCategory);
            this.grpProduct.Controls.Add(this.lblPrice);
            this.grpProduct.Controls.Add(this.txtPrice);
            this.grpProduct.Controls.Add(this.lblRecipe);
            this.grpProduct.Controls.Add(this.dgvRecipe);
            this.grpProduct.Controls.Add(this.cmbRawMaterial);
            this.grpProduct.Controls.Add(this.nudAmount);
            this.grpProduct.Controls.Add(this.lblUnit);
            this.grpProduct.Controls.Add(this.btnAddItem);
            this.grpProduct.Controls.Add(this.btnRemoveItem);

            this.lblName.Font = Theme.Normal;
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(14, 34);
            this.lblName.Size = new System.Drawing.Size(90, 24);
            this.lblName.Text = "Name:";
            this.txtName.Font = Theme.Normal;
            this.txtName.Location = new System.Drawing.Point(110, 31);
            this.txtName.Size = new System.Drawing.Size(270, 25);
            this.txtName.MaxLength = 50;

            this.lblCategory.Font = Theme.Normal;
            this.lblCategory.ForeColor = System.Drawing.Color.Black;
            this.lblCategory.Location = new System.Drawing.Point(14, 70);
            this.lblCategory.Size = new System.Drawing.Size(90, 24);
            this.lblCategory.Text = "Category:";
            this.cmbCategory.Font = Theme.Normal;
            this.cmbCategory.Location = new System.Drawing.Point(110, 67);
            this.cmbCategory.Size = new System.Drawing.Size(270, 25);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.toolTip1.SetToolTip(this.cmbCategory, "Pick from the list or type a new category");

            this.lblPrice.Font = Theme.Normal;
            this.lblPrice.ForeColor = System.Drawing.Color.Black;
            this.lblPrice.Location = new System.Drawing.Point(14, 106);
            this.lblPrice.Size = new System.Drawing.Size(90, 24);
            this.lblPrice.Text = "Price (TL):";
            this.txtPrice.Font = Theme.Normal;
            this.txtPrice.Location = new System.Drawing.Point(110, 103);
            this.txtPrice.Size = new System.Drawing.Size(120, 25);

            this.lblRecipe.Location = new System.Drawing.Point(14, 142);
            this.lblRecipe.Size = new System.Drawing.Size(380, 24);
            this.lblRecipe.Text = "Recipe (for 1 item)";

            Theme.Grid(this.dgvRecipe);
            this.dgvRecipe.Font = Theme.Normal;
            this.dgvRecipe.Location = new System.Drawing.Point(16, 168);
            this.dgvRecipe.Size = new System.Drawing.Size(364, 200);
            this.dgvRecipe.Columns.Add("colRawMaterial", "Raw Material");
            this.dgvRecipe.Columns.Add("colAmount", "Amount");
            this.dgvRecipe.Columns.Add("colUnit", "Unit");

            this.cmbRawMaterial.Font = Theme.Normal;
            this.cmbRawMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRawMaterial.Location = new System.Drawing.Point(16, 380);
            this.cmbRawMaterial.Size = new System.Drawing.Size(170, 25);
            this.cmbRawMaterial.SelectedIndexChanged += new System.EventHandler(this.cmbRawMaterial_SelectedIndexChanged);

            this.nudAmount.Font = Theme.Normal;
            this.nudAmount.DecimalPlaces = 1;
            this.nudAmount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudAmount.Location = new System.Drawing.Point(194, 380);
            this.nudAmount.Size = new System.Drawing.Size(90, 25);
            this.nudAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblUnit.Font = Theme.Normal;
            this.lblUnit.ForeColor = System.Drawing.Color.Black;
            this.lblUnit.Location = new System.Drawing.Point(290, 382);
            this.lblUnit.Size = new System.Drawing.Size(60, 24);

            this.btnAddItem.Location = new System.Drawing.Point(16, 418);
            this.btnAddItem.Size = new System.Drawing.Size(180, 36);
            this.btnAddItem.Text = "Add Material";
            Theme.StyleButton(this.btnAddItem, Theme.Coffee);
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            this.toolTip1.SetToolTip(this.btnAddItem, "If the material is already in the recipe, its amount is updated");

            this.btnRemoveItem.Location = new System.Drawing.Point(204, 418);
            this.btnRemoveItem.Size = new System.Drawing.Size(176, 36);
            this.btnRemoveItem.Text = "Remove Selected";
            Theme.StyleButton(this.btnRemoveItem, System.Drawing.Color.DimGray);
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            //
            // bottom buttons
            //
            this.btnNew.Location = new System.Drawing.Point(462, 530);
            this.btnNew.Size = new System.Drawing.Size(130, 40);
            this.btnNew.Text = "New Product";
            Theme.StyleButton(this.btnNew, Theme.Coffee);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            this.btnSave.Location = new System.Drawing.Point(602, 530);
            this.btnSave.Size = new System.Drawing.Size(140, 40);
            this.btnSave.Text = "Save";
            Theme.StyleButton(this.btnSave, Theme.Green);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnDelete.Location = new System.Drawing.Point(752, 530);
            this.btnDelete.Size = new System.Drawing.Size(130, 40);
            this.btnDelete.Text = "Delete";
            Theme.StyleButton(this.btnDelete, Theme.Red);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.lblStatus.ForeColor = Theme.Green;
            this.lblStatus.Location = new System.Drawing.Point(16, 530);
            this.lblStatus.Size = new System.Drawing.Size(430, 40);
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            //
            // ProductForm
            //
            Theme.Form(this);
            this.ClientSize = new System.Drawing.Size(910, 585);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.grpProduct);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProductForm";
            this.Text = "Products & Recipes";
            this.Load += new System.EventHandler(this.ProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.grpProduct.ResumeLayout(false);
            this.grpProduct.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblRecipe;
        private System.Windows.Forms.DataGridView dgvRecipe;
        private System.Windows.Forms.ComboBox cmbRawMaterial;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
