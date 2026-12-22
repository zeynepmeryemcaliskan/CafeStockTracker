using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CafeStockTracker.Data;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// Screen 5: daily revenue, best sellers and raw material consumption chart.
    /// Chart steps are the Week 13 checklist: SELECT -> reader loop -> Series with a
    /// name and ChartType -> Points.AddXY per row.
    /// </summary>
    public partial class ReportForm : Form
    {
        private const string ChartConsumption = "Raw Material Consumption";
        private const string ChartRevenue = "Daily Revenue";
        private const string ChartBestSellers = "Best-Selling Products";

        public ReportForm()
        {
            InitializeComponent();
            Theme.AddHeaderBand(this, lblTitle, "Revenue, sales and raw material consumption", IconType.Chart);
            cmbChart.Items.AddRange(new object[] { ChartConsumption, ChartRevenue, ChartBestSellers });
            cmbChart.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddDays(-6);
            dtpTo.Value = DateTime.Today;
        }

        private void ReportForm_Load(object sender, EventArgs e) => ShowReport();

        private void btnShow_Click(object sender, EventArgs e) => ShowReport();

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            ShowReport();
        }

        private void btnLast7Days_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-6);
            dtpTo.Value = DateTime.Today;
            ShowReport();
        }

        private void cmbChart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Visible) ShowReport();
        }

        private void ShowReport()
        {
            DateTime start = dtpFrom.Value.Date, end = dtpTo.Value.Date;
            if (start > end)
            {
                MessageBox.Show("The start date cannot be after the end date.", "Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var daily = ReportRepo.DailyRevenue(start, end);
                decimal revenue = daily.Sum(g => g.Revenue);
                int qty = daily.Sum(g => g.SaleCount);
                decimal today = ReportRepo.DailyRevenue(DateTime.Today, DateTime.Today).Sum(g => g.Revenue);

                lblRevenue.Text = $"Revenue in range\n{revenue:N2} TL";
                lblSales.Text = $"Number of sales\n{qty}";
                lblAverage.Text = $"Average receipt\n{(qty == 0 ? 0 : revenue / qty):N2} TL";
                lblToday.Text = $"Today's revenue\n{today:N2} TL";

                DataTable bestSellers = ReportRepo.BestSellers(start, end);
                dgvBestSellers.DataSource = bestSellers;
                if (dgvBestSellers.Columns.Contains("Revenue")) dgvBestSellers.Columns["Revenue"].DefaultCellStyle.Format = "N2";
                if (dgvBestSellers.Columns.Contains("Product")) dgvBestSellers.Columns["Product"].FillWeight = 160;

                DrawChart(start, end, bestSellers);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not load the report", ex);
                MessageBox.Show("Could not load the report: " + ex.Message, "Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawChart(DateTime start, DateTime end, DataTable bestSellers)
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();
            string choice = cmbChart.SelectedItem?.ToString() ?? ChartConsumption;
            chart1.Titles.Add(new Title($"{choice}  ({start:dd/MM/yyyy} – {end:dd/MM/yyyy})"));

            chart1.Titles[0].Font = Theme.BoldFont;
            chart1.Titles[0].ForeColor = Theme.Espresso;
            chart1.Titles[0].Alignment = System.Drawing.ContentAlignment.TopLeft;

            var series = new Series(choice)
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Theme.Caramel,
                BorderColor = Theme.Coffee,
                LabelForeColor = Theme.Espresso,
                Font = Theme.Small,
            };
            series["PointWidth"] = "0.6";

            if (choice == ChartConsumption)
            {
                foreach (var t in ReportRepo.Consumption(start, end))
                    series.Points.AddXY($"{t.Name} ({t.Unit.Symbol()})", Math.Round(t.Amount, 1));
                chart1.ChartAreas[0].AxisY.Title = "Amount consumed";
            }
            else if (choice == ChartRevenue)
            {
                series.ChartType = SeriesChartType.SplineArea;
                series.Color = System.Drawing.Color.FromArgb(70, Theme.Caramel);
                series.BorderColor = Theme.Coffee;
                series.BorderWidth = 3;
                series.MarkerColor = Theme.Coffee;
                series.MarkerStyle = MarkerStyle.Circle;
                series.MarkerSize = 8;
                series.LabelFormat = "N0";
                // every day of the range, also the days without sales (0 TL)
                var daily = ReportRepo.DailyRevenue(start, end).ToDictionary(g => g.Day, g => g.Revenue);
                for (DateTime g = start; g <= end; g = g.AddDays(1))
                    series.Points.AddXY(g.ToString("dd/MM"), daily.TryGetValue(g, out decimal c) ? c : 0m);
                chart1.ChartAreas[0].AxisY.Title = "TL";
            }
            else
            {
                foreach (DataRow r in bestSellers.Rows)
                    series.Points.AddXY(r["Product"].ToString(), Convert.ToInt32(r["Qty"]));
                chart1.ChartAreas[0].AxisY.Title = "Qty";
            }

            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -30;
            chart1.Series.Add(series);
        }
    }
}
