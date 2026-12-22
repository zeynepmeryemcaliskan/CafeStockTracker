using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Logic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>Screen 1: login for both roles (Manager / Cashier).</summary>
    public partial class LoginForm : Form
    {
        private readonly LoginService _service = new LoginService();

        /// <summary>The logged-in user; set only when DialogResult is OK.</summary>
        public Staff LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            lblCafe.Text = ConfigurationManager.AppSettings["CafeName"] ?? "Cafe";
        }

        /// <summary>Left brand panel: gradient, soft circles and the cup icon (drawn, no image file).</summary>
        private void pnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = pnlBrand.ClientRectangle;
            using (var brush = new LinearGradientBrush(r, Theme.Coffee, Theme.Espresso, 90f))
                g.FillRectangle(brush, r);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
            {
                g.FillEllipse(b, -80, -60, 220, 220);
                g.FillEllipse(b, r.Width - 110, r.Height - 150, 240, 240);
            }
            var circle = new Rectangle((r.Width - 104) / 2, 90, 104, 104);
            using (var b = new SolidBrush(Color.FromArgb(38, 255, 255, 255))) g.FillEllipse(b, circle);
            using (var p = new Pen(Color.FromArgb(90, Theme.Caramel), 2f)) g.DrawEllipse(p, Rectangle.Inflate(circle, 6, 6));
            IconPainter.Draw(g, IconType.Cup, Rectangle.Inflate(circle, -24, -24), Color.White, 3.2f);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                valid = false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                valid = false;
            }
            if (!valid) return;

            try
            {
                Staff p = _service.Login(txtUsername.Text, txtPassword.Text);
                if (p != null)
                {
                    LoggedInUser = p;
                    DialogResult = DialogResult.OK;   // closes the dialog
                    return;
                }
            }
            catch (SqliteException ex)
            {
                Logger.Error("Database error during login", ex);
                MessageBox.Show("Database error: " + ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_service.IsLocked)
            {
                MessageBox.Show($"{_service.MaxAttempts} failed login attempts. The application will close.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                DialogResult = DialogResult.Abort;
                return;
            }

            lblStatus.Text = $"Wrong username or password.\nAttempts left: {_service.AttemptsLeft}";
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
