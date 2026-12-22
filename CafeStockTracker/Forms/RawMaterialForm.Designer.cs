namespace CafeStockTracker.Forms
{
    partial class RawMaterialForm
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
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvRawMaterials = new System.Windows.Forms.DataGridView();
            this.lblMovements = new System.Windows.Forms.Label();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblUnitCaption = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblCritical = new System.Windows.Forms.Label();
            this.nudCritical = new System.Windows.Forms.NumericUpDown();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpStockEntry = new System.Windows.Forms.GroupBox();
            this.lblEntryAmount = new System.Windows.Forms.Label();
            this.nudEntry = new System.Windows.Forms.NumericUpDown();
            this.lblEntryUnit = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnAddStock = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRawMaterials)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCritical)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEntry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.grpStockEntry.SuspendLayout();
            this.SuspendLayout();
            //
            // titles
            //
            this.lblTitle.Font = Theme.Title;
            this.lblTitle.ForeColor = Theme.Espresso;
            this.lblTitle.Location = new System.Drawing.Point(14, 10);
            this.lblTitle.Size = new System.Drawing.Size(300, 34);
            this.lblTitle.Text = "Raw Material Stock";
            this.lblSummary.ForeColor = System.Drawing.Color.Gray;
            this.lblSummary.Location = new System.Drawing.Point(320, 18);
            this.lblSummary.Size = new System.Drawing.Size(300, 24);
            //
            // dgvRawMaterials
            //
            Theme.Grid(this.dgvRawMaterials);
            this.dgvRawMaterials.Location = new System.Drawing.Point(16, 50);
            this.dgvRawMaterials.Size = new System.Drawing.Size(560, 290);
            this.dgvRawMaterials.Columns.Add("colName", "Raw Material");
            this.dgvRawMaterials.Columns.Add("colUnit", "Unit");
            this.dgvRawMaterials.Columns.Add("colInStock", "In Stock");
            this.dgvRawMaterials.Columns.Add("colCritical", "Critical Level");
            this.dgvRawMaterials.Columns.Add("colStatus", "Status");
            this.dgvRawMaterials.Columns[0].FillWeight = 150;
            this.dgvRawMaterials.Columns[1].FillWeight = 60;
            this.dgvRawMaterials.SelectionChanged += new System.EventHandler(this.dgvRawMaterials_SelectionChanged);
            //
            // movements
            //
            this.lblMovements.Font = Theme.BoldFont;
            this.lblMovements.ForeColor = Theme.Espresso;
            this.lblMovements.Location = new System.Drawing.Point(14, 350);
            this.lblMovements.Size = new System.Drawing.Size(560, 24);
            this.lblMovements.Text = "Stock movements (selected material, last 50)";
            Theme.Grid(this.dgvMovements);
            this.dgvMovements.Location = new System.Drawing.Point(16, 376);
            this.dgvMovements.Size = new System.Drawing.Size(560, 200);
            //
            // grpDetails
            //
            this.grpDetails.Location = new System.Drawing.Point(592, 44);
            this.grpDetails.Size = new System.Drawing.Size(330, 220);
            this.grpDetails.Font = Theme.BoldFont;
            this.grpDetails.ForeColor = Theme.Espresso;
            this.grpDetails.Text = "New Raw Material";
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblUnitCaption);
            this.grpDetails.Controls.Add(this.cmbUnit);
            this.grpDetails.Controls.Add(this.lblCritical);
            this.grpDetails.Controls.Add(this.nudCritical);
            this.grpDetails.Controls.Add(this.btnNew);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.btnDelete);

            this.lblName.Font = Theme.Normal;
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(14, 34);
            this.lblName.Size = new System.Drawing.Size(100, 24);
            this.lblName.Text = "Name:";
            this.txtName.Font = Theme.Normal;
            this.txtName.Location = new System.Drawing.Point(120, 31);
            this.txtName.Size = new System.Drawing.Size(190, 25);
            this.txtName.MaxLength = 50;

            this.lblUnitCaption.Font = Theme.Normal;
            this.lblUnitCaption.ForeColor = System.Drawing.Color.Black;
            this.lblUnitCaption.Location = new System.Drawing.Point(14, 70);
            this.lblUnitCaption.Size = new System.Drawing.Size(100, 24);
            this.lblUnitCaption.Text = "Unit:";
            this.cmbUnit.Font = Theme.Normal;
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Location = new System.Drawing.Point(120, 67);
            this.cmbUnit.Size = new System.Drawing.Size(190, 25);

            this.lblCritical.Font = Theme.Normal;
            this.lblCritical.ForeColor = System.Drawing.Color.Black;
            this.lblCritical.Location = new System.Drawing.Point(14, 106);
            this.lblCritical.Size = new System.Drawing.Size(100, 24);
            this.lblCritical.Text = "Critical level:";
            this.nudCritical.Font = Theme.Normal;
            this.nudCritical.DecimalPlaces = 1;
            this.nudCritical.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudCritical.Location = new System.Drawing.Point(120, 103);
            this.nudCritical.Size = new System.Drawing.Size(120, 25);

            this.btnNew.Location = new System.Drawing.Point(14, 160);
            this.btnNew.Size = new System.Drawing.Size(92, 38);
            this.btnNew.Text = "New";
            Theme.StyleButton(this.btnNew, Theme.Coffee);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnSave.Location = new System.Drawing.Point(116, 160);
            this.btnSave.Size = new System.Drawing.Size(98, 38);
            this.btnSave.Text = "Save";
            Theme.StyleButton(this.btnSave, Theme.Green);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnDelete.Location = new System.Drawing.Point(224, 160);
            this.btnDelete.Size = new System.Drawing.Size(86, 38);
            this.btnDelete.Text = "Delete";
            Theme.StyleButton(this.btnDelete, Theme.Red);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // grpStockEntry (stock entry)
            //
            this.grpStockEntry.Location = new System.Drawing.Point(592, 276);
            this.grpStockEntry.Size = new System.Drawing.Size(330, 210);
            this.grpStockEntry.Font = Theme.BoldFont;
            this.grpStockEntry.ForeColor = Theme.Espresso;
            this.grpStockEntry.Text = "Stock Entry";
            this.grpStockEntry.Controls.Add(this.lblEntryAmount);
            this.grpStockEntry.Controls.Add(this.nudEntry);
            this.grpStockEntry.Controls.Add(this.lblEntryUnit);
            this.grpStockEntry.Controls.Add(this.lblNote);
            this.grpStockEntry.Controls.Add(this.txtNote);
            this.grpStockEntry.Controls.Add(this.btnAddStock);

            this.lblEntryAmount.Font = Theme.Normal;
            this.lblEntryAmount.ForeColor = System.Drawing.Color.Black;
            this.lblEntryAmount.Location = new System.Drawing.Point(14, 36);
            this.lblEntryAmount.Size = new System.Drawing.Size(100, 24);
            this.lblEntryAmount.Text = "Amount:";
            this.nudEntry.Font = Theme.Normal;
            this.nudEntry.DecimalPlaces = 1;
            this.nudEntry.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudEntry.Location = new System.Drawing.Point(120, 33);
            this.nudEntry.Size = new System.Drawing.Size(120, 25);
            this.lblEntryUnit.Font = Theme.Normal;
            this.lblEntryUnit.ForeColor = System.Drawing.Color.Black;
            this.lblEntryUnit.Location = new System.Drawing.Point(246, 36);
            this.lblEntryUnit.Size = new System.Drawing.Size(60, 24);

            this.lblNote.Font = Theme.Normal;
            this.lblNote.ForeColor = System.Drawing.Color.Black;
            this.lblNote.Location = new System.Drawing.Point(14, 74);
            this.lblNote.Size = new System.Drawing.Size(100, 24);
            this.lblNote.Text = "Note:";
            this.txtNote.Font = Theme.Normal;
            this.txtNote.Location = new System.Drawing.Point(120, 71);
            this.txtNote.Size = new System.Drawing.Size(190, 25);
            this.txtNote.MaxLength = 100;

            this.btnAddStock.Location = new System.Drawing.Point(14, 120);
            this.btnAddStock.Size = new System.Drawing.Size(296, 44);
            this.btnAddStock.Text = "+  Add to Stock";
            Theme.StyleButton(this.btnAddStock, Theme.Green);
            this.btnAddStock.Click += new System.EventHandler(this.btnAddStock_Click);

            this.lblStatus.ForeColor = Theme.Green;
            this.lblStatus.Location = new System.Drawing.Point(592, 496);
            this.lblStatus.Size = new System.Drawing.Size(330, 60);

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            //
            // RawMaterialForm
            //
            Theme.Form(this);
            this.ClientSize = new System.Drawing.Size(945, 592);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvRawMaterials);
            this.Controls.Add(this.lblMovements);
            this.Controls.Add(this.dgvMovements);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpStockEntry);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RawMaterialForm";
            this.Text = "Raw Material Stock";
            this.Load += new System.EventHandler(this.RawMaterialForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRawMaterials)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCritical)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEntry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.grpStockEntry.ResumeLayout(false);
            this.grpStockEntry.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvRawMaterials;
        private System.Windows.Forms.Label lblMovements;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblUnitCaption;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblCritical;
        private System.Windows.Forms.NumericUpDown nudCritical;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpStockEntry;
        private System.Windows.Forms.Label lblEntryAmount;
        private System.Windows.Forms.NumericUpDown nudEntry;
        private System.Windows.Forms.Label lblEntryUnit;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnAddStock;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
