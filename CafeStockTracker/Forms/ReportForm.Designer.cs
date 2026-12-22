namespace CafeStockTracker.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>KPI card: the form sets Text = "caption\nvalue", KpiLabel draws it.</summary>
        private System.Windows.Forms.Label Card(System.Drawing.Point konum, System.Drawing.Color accent, IconType icon)
        {
            return new KpiLabel
            {
                Location = konum,
                Size = new System.Drawing.Size(219, 72),
                Accent = accent,
                Icon = icon,
            };
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnLast7Days = new System.Windows.Forms.Button();
            this.lblRevenue = Card(new System.Drawing.Point(16, 92), Theme.Green, IconType.Chart);
            this.lblSales = Card(new System.Drawing.Point(241, 92), Theme.Caramel, IconType.Cart);
            this.lblAverage = Card(new System.Drawing.Point(466, 92), Theme.Coffee, IconType.Recipe);
            this.lblToday = Card(new System.Drawing.Point(691, 92), System.Drawing.Color.FromArgb(74, 90, 120), IconType.Cup);
            this.lblBestSellers = new System.Windows.Forms.Label();
            this.dgvBestSellers = new System.Windows.Forms.DataGridView();
            this.lblChart = new System.Windows.Forms.Label();
            this.cmbChart = new System.Windows.Forms.ComboBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBestSellers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            //
            // header + date range
            //
            this.lblTitle.Font = Theme.Title;
            this.lblTitle.ForeColor = Theme.Espresso;
            this.lblTitle.Location = new System.Drawing.Point(14, 10);
            this.lblTitle.Size = new System.Drawing.Size(200, 34);
            this.lblTitle.Text = "Reports";

            this.lblFrom.Location = new System.Drawing.Point(16, 55);
            this.lblFrom.Size = new System.Drawing.Size(80, 24);
            this.lblFrom.Text = "From:";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpFrom.Location = new System.Drawing.Point(98, 52);
            this.dtpFrom.Size = new System.Drawing.Size(120, 25);

            this.lblTo.Location = new System.Drawing.Point(232, 55);
            this.lblTo.Size = new System.Drawing.Size(50, 24);
            this.lblTo.Text = "To:";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.CustomFormat = "dd/MM/yyyy";
            this.dtpTo.Location = new System.Drawing.Point(284, 52);
            this.dtpTo.Size = new System.Drawing.Size(120, 25);

            this.btnShow.Location = new System.Drawing.Point(420, 48);
            this.btnShow.Size = new System.Drawing.Size(110, 34);
            this.btnShow.Text = "Show";
            Theme.StyleButton(this.btnShow, Theme.Green);
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            this.btnToday.Location = new System.Drawing.Point(540, 48);
            this.btnToday.Size = new System.Drawing.Size(90, 34);
            this.btnToday.Text = "Today";
            Theme.StyleButton(this.btnToday, Theme.Coffee);
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            this.btnLast7Days.Location = new System.Drawing.Point(640, 48);
            this.btnLast7Days.Size = new System.Drawing.Size(110, 34);
            this.btnLast7Days.Text = "Last 7 Days";
            Theme.StyleButton(this.btnLast7Days, Theme.Coffee);
            this.btnLast7Days.Click += new System.EventHandler(this.btnLast7Days_Click);
            //
            // best sellers
            //
            this.lblBestSellers.Font = Theme.BoldFont;
            this.lblBestSellers.ForeColor = Theme.Espresso;
            this.lblBestSellers.Location = new System.Drawing.Point(14, 166);
            this.lblBestSellers.Size = new System.Drawing.Size(300, 24);
            this.lblBestSellers.Text = "Best-selling products";
            Theme.Grid(this.dgvBestSellers);
            this.dgvBestSellers.Location = new System.Drawing.Point(16, 192);
            this.dgvBestSellers.Size = new System.Drawing.Size(300, 380);
            //
            // chart
            //
            this.lblChart.Font = Theme.BoldFont;
            this.lblChart.ForeColor = Theme.Espresso;
            this.lblChart.Location = new System.Drawing.Point(332, 166);
            this.lblChart.Size = new System.Drawing.Size(70, 24);
            this.lblChart.Text = "Chart:";
            this.cmbChart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChart.Location = new System.Drawing.Point(404, 163);
            this.cmbChart.Size = new System.Drawing.Size(220, 25);
            this.cmbChart.SelectedIndexChanged += new System.EventHandler(this.cmbChart_SelectedIndexChanged);

            chartArea1.Name = "ChartArea1";
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(238, 232, 226);
            chartArea1.AxisX.LineColor = Theme.Border;
            chartArea1.AxisY.LineColor = System.Drawing.Color.Transparent;
            chartArea1.AxisX.LabelStyle.ForeColor = Theme.TextGrey;
            chartArea1.AxisY.LabelStyle.ForeColor = Theme.TextGrey;
            chartArea1.AxisX.LabelStyle.Font = Theme.Small;
            chartArea1.AxisY.LabelStyle.Font = Theme.Small;
            chartArea1.AxisY.TitleForeColor = Theme.TextGrey;
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.BackColor = System.Drawing.Color.White;
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Location = new System.Drawing.Point(332, 192);
            this.chart1.Size = new System.Drawing.Size(574, 380);
            this.chart1.BorderlineColor = Theme.Border;
            this.chart1.BackColor = System.Drawing.Color.White;
            this.chart1.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            //
            // ReportForm
            //
            Theme.Form(this);
            this.ClientSize = new System.Drawing.Size(925, 590);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.btnLast7Days);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblSales);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblToday);
            this.Controls.Add(this.lblBestSellers);
            this.Controls.Add(this.dgvBestSellers);
            this.Controls.Add(this.lblChart);
            this.Controls.Add(this.cmbChart);
            this.Controls.Add(this.chart1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportForm";
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBestSellers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnLast7Days;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Label lblBestSellers;
        private System.Windows.Forms.DataGridView dgvBestSellers;
        private System.Windows.Forms.Label lblChart;
        private System.Windows.Forms.ComboBox cmbChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
