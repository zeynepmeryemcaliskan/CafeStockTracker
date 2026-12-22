namespace CafeStockTracker.Forms
{
    partial class LoginForm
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
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblCafe = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnlBrand.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBrand (left brand panel, painted in pnlMarka_Paint)
            //
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Width = 300;
            this.pnlBrand.BackColor = Theme.Espresso;
            this.pnlBrand.Controls.Add(this.lblCafe);
            this.pnlBrand.Controls.Add(this.lblSubtitle);
            this.pnlBrand.Controls.Add(this.lblFooter);
            this.pnlBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBrand_Paint);
            //
            // lblCafe
            //
            this.lblCafe.BackColor = System.Drawing.Color.Transparent;
            this.lblCafe.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCafe.ForeColor = System.Drawing.Color.White;
            this.lblCafe.Location = new System.Drawing.Point(10, 214);
            this.lblCafe.Size = new System.Drawing.Size(280, 44);
            this.lblCafe.Text = "Cafe";
            this.lblCafe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.ForeColor = Theme.CaramelLight;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.Location = new System.Drawing.Point(10, 258);
            this.lblSubtitle.Size = new System.Drawing.Size(280, 26);
            this.lblSubtitle.Text = "Stock and Recipe Tracking";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblFooter
            //
            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(190, 170, 155);
            this.lblFooter.Font = Theme.Small;
            this.lblFooter.Location = new System.Drawing.Point(10, 382);
            this.lblFooter.Size = new System.Drawing.Size(280, 20);
            this.lblFooter.Text = "CPE 317 · Karabük University";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblWelcome / lblNote
            //
            this.lblWelcome.Font = Theme.LargeTitle;
            this.lblWelcome.ForeColor = Theme.Espresso;
            this.lblWelcome.Location = new System.Drawing.Point(342, 44);
            this.lblWelcome.Size = new System.Drawing.Size(320, 40);
            this.lblWelcome.Text = "Welcome";
            this.lblNote.ForeColor = Theme.TextGrey;
            this.lblNote.Location = new System.Drawing.Point(345, 86);
            this.lblNote.Size = new System.Drawing.Size(320, 22);
            this.lblNote.Text = "Sign in with your account to continue.";
            //
            // lblUsername / txtUsername
            //
            this.lblUsername.Font = Theme.BoldFont;
            this.lblUsername.ForeColor = Theme.Coffee;
            this.lblUsername.Location = new System.Drawing.Point(344, 130);
            this.lblUsername.Size = new System.Drawing.Size(200, 22);
            this.lblUsername.Text = "Username";
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = Theme.Input;
            this.txtUsername.Location = new System.Drawing.Point(346, 154);
            this.txtUsername.Size = new System.Drawing.Size(310, 27);
            this.txtUsername.TabIndex = 0;
            //
            // lblPassword / txtPassword
            //
            this.lblPassword.Font = Theme.BoldFont;
            this.lblPassword.ForeColor = Theme.Coffee;
            this.lblPassword.Location = new System.Drawing.Point(344, 196);
            this.lblPassword.Size = new System.Drawing.Size(200, 22);
            this.lblPassword.Text = "Password";
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = Theme.Input;
            this.txtPassword.Location = new System.Drawing.Point(346, 220);
            this.txtPassword.Size = new System.Drawing.Size(310, 27);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(346, 270);
            this.btnLogin.Size = new System.Drawing.Size(310, 46);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In";
            Theme.StyleButton(this.btnLogin, Theme.Coffee);
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // lblStatus
            //
            this.lblStatus.Font = Theme.BoldFont;
            this.lblStatus.ForeColor = Theme.Red;
            this.lblStatus.Location = new System.Drawing.Point(344, 326);
            this.lblStatus.Size = new System.Drawing.Size(320, 40);
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = Theme.TextGrey;
            this.lblHint.Location = new System.Drawing.Point(344, 382);
            this.lblHint.Size = new System.Drawing.Size(320, 20);
            this.lblHint.Text = "Demo: admin / admin123  ·  cashier / cash123";
            //
            // errorProvider1
            //
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            //
            // LoginForm
            //
            Theme.Form(this);
            this.BackColor = Theme.Card;
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.Text = "Login";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pnlBrand.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblCafe;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
