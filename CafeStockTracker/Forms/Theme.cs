using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// One place for colors, fonts and the shared look of every screen (Week 6:
    /// professional GUI = consistent GUI). Forms only call these helpers, so the
    /// whole application can be re-styled from this file.
    /// </summary>
    internal static class Theme
    {
        // ---------------------------------------------------------------- palette
        public static readonly Color Espresso = Color.FromArgb(62, 39, 35);     // espresso
        public static readonly Color Coffee = Color.FromArgb(109, 76, 65);        // coffee
        public static readonly Color Caramel = Color.FromArgb(200, 135, 90);     // accent
        public static readonly Color CaramelLight = Color.FromArgb(246, 232, 218);
        public static readonly Color Cream = Color.FromArgb(247, 242, 236);       // window background
        public static readonly Color Card = Color.White;                         // card surface
        public static readonly Color Border = Color.FromArgb(232, 222, 211);      // card border
        public static readonly Color TextDark = Color.FromArgb(43, 33, 28);
        public static readonly Color TextGrey = Color.FromArgb(138, 123, 112);
        public static readonly Color Green = Color.FromArgb(46, 125, 79);
        public static readonly Color GreenLight = Color.FromArgb(226, 242, 231);
        public static readonly Color Red = Color.FromArgb(192, 57, 43);
        public static readonly Color RedLight = Color.FromArgb(253, 236, 234);
        public static readonly Color Orange = Color.FromArgb(214, 137, 16);
        public static readonly Color Yellow = Color.FromArgb(255, 244, 214);
        public static readonly Color Grey = Color.FromArgb(120, 110, 104);

        // ---------------------------------------------------------------- fonts
        public static readonly Font Normal = new Font("Segoe UI", 10F);
        public static readonly Font Small = new Font("Segoe UI", 8.75F);
        public static readonly Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Title = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font LargeTitle = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font Input = new Font("Segoe UI", 11F);

        /// <summary>Category → card color (sales screen and product list).</summary>
        public static Color CategoryColor(string category)
        {
            switch (category)
            {
                case "Coffee": return Coffee;
                case "Tea": return Color.FromArgb(94, 124, 63);
                case "Dessert": return Color.FromArgb(196, 106, 60);
                default: return Color.FromArgb(110, 84, 148);
            }
        }

        public static Color CategoryIcon(string category, out IconType icon)
        {
            switch (category)
            {
                case "Tea": icon = IconType.TeaGlass; break;
                case "Dessert": icon = IconType.Cookie; break;
                default: icon = IconType.Cup; break;
            }
            return CategoryColor(category);
        }

        // ---------------------------------------------------------------- color math

        public static Color Lighten(Color c, float ratio) =>
            Color.FromArgb(c.A, (int)(c.R + (255 - c.R) * ratio), (int)(c.G + (255 - c.G) * ratio), (int)(c.B + (255 - c.B) * ratio));

        public static Color Darken(Color c, float ratio) =>
            Color.FromArgb(c.A, (int)(c.R * (1 - ratio)), (int)(c.G * (1 - ratio)), (int)(c.B * (1 - ratio)));

        /// <summary>Rounded rectangle path used by all custom-drawn controls.</summary>
        public static GraphicsPath RoundedPath(RectangleF r, float yaricap)
        {
            var path = new GraphicsPath();
            float d = Math.Min(yaricap * 2, Math.Min(r.Width, r.Height));
            if (d <= 1) { path.AddRectangle(r); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ---------------------------------------------------------------- forms & controls

        public static void Form(Form f)
        {
            f.BackColor = Cream;
            f.ForeColor = TextDark;
            f.Font = Normal;
            f.StartPosition = FormStartPosition.CenterScreen;
        }

        public static readonly Color Disabled = Color.FromArgb(214, 207, 200);

        /// <summary>
        /// Flat button with hover / pressed colors and a hand cursor. A disabled flat button
        /// keeps its color in WinForms, so it is greyed out here when Enabled changes.
        /// Grey (DimGray) buttons in the designers become secondary (outlined) buttons.
        /// </summary>
        public static void StyleButton(Button b, Color color)
        {
            if (color.ToArgb() == Color.DimGray.ToArgb()) { SecondaryButton(b); return; }
            b.EnabledChanged += (o, e) =>
            {
                b.BackColor = b.Enabled ? color : Disabled;
                b.FlatAppearance.MouseOverBackColor = b.Enabled ? Lighten(color, 0.12f) : Disabled;
            };
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Lighten(color, 0.12f);
            b.FlatAppearance.MouseDownBackColor = Darken(color, 0.15f);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = BoldFont;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>Secondary button: white with a thin border (for less important actions).</summary>
        public static void SecondaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.MouseOverBackColor = CaramelLight;
            b.FlatAppearance.MouseDownBackColor = Lighten(Caramel, 0.55f);
            b.BackColor = Card;
            b.ForeColor = Coffee;
            b.Font = BoldFont;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        public static void Grid(DataGridView g)
        {
            g.BackgroundColor = Card;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(240, 234, 227);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ScrollBars = ScrollBars.Vertical;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;
            g.RowTemplate.Height = 32;
            g.ColumnHeadersDefaultCellStyle.BackColor = CaramelLight;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Espresso;
            g.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = CaramelLight;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.Font = Normal;
            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.BackColor = Card;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Lighten(Caramel, 0.55f);
            g.DefaultCellStyle.SelectionForeColor = Espresso;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 249, 245);
        }

        /// <summary>A GroupBox drawn as a white card section.</summary>
        public static void StyleGroup(GroupBox g)
        {
            g.BackColor = Card;
            g.ForeColor = Coffee;
            g.Font = BoldFont;
            foreach (Control c in g.Controls)
                if (c is Label) c.ForeColor = TextDark;
        }

        /// <summary>
        /// Gives the older screens the same look as the main ones: a header band at the
        /// top (replacing their title label), white card groups, bordered inputs.
        /// Every control is moved down by the header height; controls that were next to
        /// the old title (above <paramref name="topLimit"/>) move into the header.
        /// </summary>
        public static HeaderBand AddHeaderBand(Form f, Label oldTitle, string subtitle, IconType icon, int topLimit = 44)
        {
            var band = new HeaderBand { Title = oldTitle.Text, Subtitle = subtitle, Icon = icon };
            band.Width = f.ClientSize.Width;   // before adding right-anchored children
            f.SuspendLayout();
            oldTitle.Visible = false;

            var others = f.Controls.Cast<Control>().Where(c => c != oldTitle && c.Dock == DockStyle.None).ToList();
            var toBand = others.Where(c => c.Top < topLimit).ToList();
            var content = others.Except(toBand).ToList();

            int shift = content.Count == 0 ? 0 : (band.Height + 16) - content.Min(c => c.Top);
            foreach (Control c in content) c.Top += shift;
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + shift);

            foreach (Control c in toBand)   // e.g. a summary label next to the title
            {
                f.Controls.Remove(c);
                c.BackColor = Color.Transparent;
                c.ForeColor = CaramelLight;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                c.Location = new Point(f.ClientSize.Width - c.Width - 20, (band.Height - c.Height) / 2);
                if (c is Label l) l.TextAlign = ContentAlignment.MiddleRight;
                band.Controls.Add(c);
            }

            f.Controls.Add(band);
            ApplyStyles(f);
            f.ResumeLayout(true);
            return band;
        }

        /// <summary>Walks the control tree and styles inputs and groups.</summary>
        public static void ApplyStyles(Control root)
        {
            foreach (Control c in root.Controls)
            {
                switch (c)
                {
                    case TextBox t: t.BorderStyle = BorderStyle.FixedSingle; break;
                    case GroupBox g: StyleGroup(g); break;
                    case ComboBox cb: cb.FlatStyle = FlatStyle.Flat; break;
                }
                if (c.HasChildren) ApplyStyles(c);
            }
        }
    }
}
