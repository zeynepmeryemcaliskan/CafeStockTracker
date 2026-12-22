using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CafeStockTracker.Forms
{
    /// <summary>Icons drawn with GDI+ lines (no image files, no emoji font needed).</summary>
    public enum IconType { None, Cup, TeaGlass, Cookie, Recipe, Box, Chart, Exit, Cart, Warning, Check, Lock, User }

    internal static class IconPainter
    {
        /// <summary>Draws an icon inside <paramref name="r"/> (a square area is used).</summary>
        public static void Draw(Graphics g, IconType kind, RectangleF r, Color color, float thickness = 0)
        {
            if (kind == IconType.None) return;
            float s = Math.Min(r.Width, r.Height);
            float x0 = r.X + (r.Width - s) / 2, y0 = r.Y + (r.Height - s) / 2;
            PointF P(float fx, float fy) => new PointF(x0 + fx * s, y0 + fy * s);
            RectangleF R(float fx, float fy, float fw, float fh) => new RectangleF(x0 + fx * s, y0 + fy * s, fw * s, fh * s);

            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = new Pen(color, thickness > 0 ? thickness : Math.Max(1.6f, s / 13f)))
            using (var b = new SolidBrush(color))
            {
                p.StartCap = p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                switch (kind)
                {
                    case IconType.Cup:
                        g.DrawLines(p, new[] { P(.16f, .40f), P(.22f, .76f), P(.64f, .76f), P(.70f, .40f), P(.16f, .40f) });
                        g.DrawArc(p, R(.60f, .45f, .22f, .20f), -90, 180);
                        g.DrawLine(p, P(.10f, .88f), P(.80f, .88f));
                        g.DrawBezier(p, P(.33f, .30f), P(.27f, .22f), P(.39f, .17f), P(.33f, .08f));
                        g.DrawBezier(p, P(.50f, .30f), P(.44f, .22f), P(.56f, .17f), P(.50f, .08f));
                        break;
                    case IconType.TeaGlass:   // tea glass
                        g.DrawLines(p, new[] { P(.28f, .14f), P(.34f, .50f), P(.28f, .86f), P(.72f, .86f), P(.66f, .50f), P(.72f, .14f) });
                        g.DrawLine(p, P(.25f, .14f), P(.75f, .14f));
                        g.FillPolygon(b, new[] { P(.32f, .62f), P(.68f, .62f), P(.71f, .84f), P(.29f, .84f) });
                        break;
                    case IconType.Cookie:
                        g.DrawEllipse(p, R(.12f, .12f, .76f, .76f));
                        foreach (var c in new[] { P(.36f, .36f), P(.60f, .32f), P(.40f, .62f), P(.64f, .58f), P(.52f, .48f) })
                            g.FillEllipse(b, c.X - s * .045f, c.Y - s * .045f, s * .09f, s * .09f);
                        break;
                    case IconType.Recipe:   // clipboard
                        using (var path = Theme.RoundedPath(R(.18f, .14f, .64f, .78f), s * .08f)) g.DrawPath(p, path);
                        g.FillRectangle(b, R(.36f, .07f, .28f, .13f));
                        g.DrawLine(p, P(.32f, .42f), P(.68f, .42f));
                        g.DrawLine(p, P(.32f, .58f), P(.68f, .58f));
                        g.DrawLine(p, P(.32f, .74f), P(.54f, .74f));
                        break;
                    case IconType.Box:
                        g.DrawPolygon(p, new[] { P(.5f, .10f), P(.88f, .29f), P(.88f, .71f), P(.5f, .90f), P(.12f, .71f), P(.12f, .29f) });
                        g.DrawLines(p, new[] { P(.12f, .29f), P(.5f, .48f), P(.88f, .29f) });
                        g.DrawLine(p, P(.5f, .48f), P(.5f, .90f));
                        break;
                    case IconType.Chart:
                        g.DrawLines(p, new[] { P(.12f, .10f), P(.12f, .88f), P(.90f, .88f) });
                        g.FillRectangle(b, R(.24f, .56f, .13f, .26f));
                        g.FillRectangle(b, R(.45f, .38f, .13f, .44f));
                        g.FillRectangle(b, R(.66f, .20f, .13f, .62f));
                        break;
                    case IconType.Exit:
                        g.DrawLines(p, new[] { P(.48f, .16f), P(.16f, .16f), P(.16f, .84f), P(.48f, .84f) });
                        g.DrawLine(p, P(.38f, .50f), P(.88f, .50f));
                        g.DrawLines(p, new[] { P(.72f, .34f), P(.88f, .50f), P(.72f, .66f) });
                        break;
                    case IconType.Cart:
                        g.DrawLines(p, new[] { P(.06f, .16f), P(.20f, .16f), P(.32f, .64f), P(.80f, .64f), P(.90f, .30f), P(.25f, .30f) });
                        g.FillEllipse(b, R(.30f, .74f, .14f, .14f));
                        g.FillEllipse(b, R(.66f, .74f, .14f, .14f));
                        break;
                    case IconType.Warning:
                        g.DrawPolygon(p, new[] { P(.5f, .10f), P(.92f, .86f), P(.08f, .86f) });
                        g.DrawLine(p, P(.5f, .38f), P(.5f, .60f));
                        g.FillEllipse(b, R(.455f, .69f, .09f, .09f));
                        break;
                    case IconType.Check:
                        g.DrawEllipse(p, R(.08f, .08f, .84f, .84f));
                        g.DrawLines(p, new[] { P(.30f, .52f), P(.45f, .66f), P(.71f, .37f) });
                        break;
                    case IconType.Lock:
                        g.DrawArc(p, R(.30f, .10f, .40f, .44f), 180, 180);
                        g.DrawLine(p, P(.30f, .32f), P(.30f, .44f));
                        g.DrawLine(p, P(.70f, .32f), P(.70f, .44f));
                        using (var path = Theme.RoundedPath(R(.18f, .44f, .64f, .46f), s * .08f)) g.DrawPath(p, path);
                        g.FillEllipse(b, R(.44f, .58f, .12f, .12f));
                        break;
                    case IconType.User:
                        g.DrawEllipse(p, R(.32f, .12f, .36f, .36f));
                        g.DrawArc(p, R(.16f, .58f, .68f, .60f), 180, 180);
                        break;
                }
            }
            g.SmoothingMode = old;
        }
    }

    // ===================================================================== header band

    /// <summary>Dark gradient band with an icon, a title and a subtitle (top of every screen).</summary>
    public class HeaderBand : Panel
    {
        private string _title = "", _subtitle = "";
        private IconType _icon;

        public HeaderBand()
        {
            Dock = DockStyle.Top;
            Height = 72;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Espresso;
        }

        [DefaultValue("")] public string Title { get => _title; set { _title = value ?? ""; Invalidate(); } }
        [DefaultValue("")] public string Subtitle { get => _subtitle; set { _subtitle = value ?? ""; Invalidate(); } }
        public IconType Icon { get => _icon; set { _icon = value; Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var brush = new LinearGradientBrush(ClientRectangle, Theme.Espresso, Theme.Coffee, 0f))
                g.FillRectangle(brush, ClientRectangle);
            using (var line = new SolidBrush(Theme.Caramel))
                g.FillRectangle(line, 0, Height - 3, Width, 3);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            int x = 20;
            if (_icon != IconType.None)
            {
                var circle = new Rectangle(20, (Height - 3 - 44) / 2, 44, 44);
                using (var b = new SolidBrush(Color.FromArgb(40, 255, 255, 255))) g.FillEllipse(b, circle);
                IconPainter.Draw(g, _icon, Rectangle.Inflate(circle, -11, -11), Color.White, 2f);
                x = circle.Right + 14;
            }
            bool hasSubtitle = _subtitle.Length > 0;
            int top = hasSubtitle ? 12 : (Height - 3 - 32) / 2;
            TextRenderer.DrawText(g, _title, Theme.Title, new Point(x, top), Color.White, TextFormatFlags.NoPrefix);
            if (hasSubtitle)
                TextRenderer.DrawText(g, _subtitle, Theme.Normal, new Point(x + 2, top + 32), Theme.CaramelLight, TextFormatFlags.NoPrefix);
        }
    }

    // ===================================================================== rounded card

    /// <summary>White rounded card with a soft shadow; child controls sit on top of it.</summary>
    public class RoundedPanel : Panel
    {
        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            Padding = new Padding(14);
        }

        [DefaultValue(14)] public int Radius { get; set; } = 14;
        public Color Fill { get; set; } = Theme.Card;
        public Color BorderColor { get; set; } = Theme.Border;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var background = new SolidBrush(Parent?.BackColor ?? Theme.Cream)) g.FillRectangle(background, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1, 1, Width - 3, Height - 4);
            using (var shadow = Theme.RoundedPath(new RectangleF(r.X, r.Y + 2, r.Width, r.Height), Radius))
            using (var gb = new SolidBrush(Color.FromArgb(18, 62, 39, 35)))
                g.FillPath(gb, shadow);
            using (var path = Theme.RoundedPath(r, Radius))
            using (var b = new SolidBrush(Fill))
            using (var p = new Pen(BorderColor))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
        }
    }

    // ===================================================================== card button

    /// <summary>
    /// Owner-drawn button used for the main menu tiles and the product cards.
    /// Filled = filled with the accent color; otherwise a white card with a colored strip.
    /// Optional progress bar (stock level) at the bottom. Raises the normal Click event.
    /// </summary>
    public class CardButton : Control, IButtonControl
    {
        private bool _hover, _pressed;
        private string _subtitle = "", _badge = "", _barText = "";
        private IconType _icon;
        private Color _accent = Theme.Coffee;
        private float _bar = -1f;

        public CardButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            Font = Theme.BoldFont;
            Size = new Size(160, 110);
            TabStop = true;
        }

        public bool Filled { get; set; }
        public Color Accent { get => _accent; set { _accent = value; Invalidate(); } }
        public IconType Icon { get => _icon; set { _icon = value; Invalidate(); } }
        public string Subtitle { get => _subtitle; set { _subtitle = value ?? ""; Invalidate(); } }
        /// <summary>Highlighted extra text (e.g. price) drawn under the title.</summary>
        public string Badge { get => _badge; set { _badge = value ?? ""; Invalidate(); } }
        /// <summary>0..1 fill of the bottom bar, negative = no bar.</summary>
        public float Bar { get => _bar; set { _bar = value; Invalidate(); } }
        public Color BarColor { get; set; } = Theme.Green;
        public string BarText { get => _barText; set { _barText = value ?? ""; Invalidate(); } }
        public Font TitleFont { get; set; } = new Font("Segoe UI", 11F, FontStyle.Bold);

        // IButtonControl lets the form use it as AcceptButton, like a normal Button
        public DialogResult DialogResult { get; set; }
        public void NotifyDefault(bool value) { }
        public void PerformClick() { if (Enabled) OnClick(EventArgs.Empty); }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Focus(); Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override bool IsInputKey(Keys k) => k == Keys.Enter || k == Keys.Space || base.IsInputKey(k);
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) PerformClick();
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var background = new SolidBrush(Parent?.BackColor ?? Theme.Cream)) g.FillRectangle(background, ClientRectangle);

            // hover lifts the card by 2 px, pressing pushes it back
            int lift = Enabled && _hover && !_pressed ? 2 : 0;
            var r = new RectangleF(2, 2 - lift + 2, Width - 5, Height - 8);
            const float yc = 12f;

            using (var shadowPath = Theme.RoundedPath(new RectangleF(r.X, r.Y + 2 + lift, r.Width, r.Height), yc))
            using (var gb = new SolidBrush(Color.FromArgb(Enabled ? (lift > 0 ? 40 : 22) : 10, 62, 39, 35)))
                g.FillPath(gb, shadowPath);

            Color accent = Enabled ? _accent : Color.FromArgb(190, 182, 176);
            Color fill = Filled ? (_pressed ? Theme.Darken(accent, .12f) : _hover && Enabled ? Theme.Lighten(accent, .1f) : accent)
                               : (Enabled ? Theme.Card : Color.FromArgb(246, 244, 242));
            Color textColor = Filled ? Color.White : (Enabled ? Theme.TextDark : Theme.TextGrey);
            Color faded = Filled ? Color.FromArgb(225, 255, 255, 255) : Theme.TextGrey;

            using (var path = Theme.RoundedPath(r, yc))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                if (!Filled)
                {
                    var oldClip = g.Clip;
                    g.SetClip(path, CombineMode.Intersect);
                    using (var strip = new SolidBrush(accent)) g.FillRectangle(strip, r.X, r.Y, r.Width, 6);
                    g.Clip = oldClip;
                    using (var p = new Pen(_hover && Enabled ? Theme.Lighten(accent, .35f) : Theme.Border)) g.DrawPath(p, path);
                }
                if (Focused && ShowFocusCues)
                    using (var p = new Pen(Theme.Caramel, 2f)) g.DrawPath(p, path);
            }

            int pad = 14;
            float x = r.X + pad, y = r.Y + (Filled ? pad : pad + 6);
            float textWidth = r.Width - 2 * pad;

            // icon in a soft circle
            if (_icon != IconType.None)
            {
                float cap = Filled ? Math.Min(52, r.Height - 2 * pad) : 34;
                RectangleF circle = Filled ? new RectangleF(x, r.Y + (r.Height - cap) / 2, cap, cap)
                                        : new RectangleF(r.Right - pad - cap, y, cap, cap);
                Color circleColor = Filled ? Color.FromArgb(45, 255, 255, 255) : Theme.Lighten(accent, .85f);
                using (var b = new SolidBrush(circleColor)) g.FillEllipse(b, circle);
                circle.Inflate(-cap * .24f, -cap * .24f);
                IconPainter.Draw(g, _icon, circle, Filled ? Color.White : accent);
                if (Filled) { x += cap + 14; textWidth -= cap + 14; }
                else textWidth -= cap + 6;
            }

            var flags = TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis;
            if (Filled)
            {
                // vertically centered title + description
                Size titleSize = TextRenderer.MeasureText(g, Text, TitleFont, new Size((int)textWidth, 1000), flags);
                Size subSize = _subtitle.Length == 0 ? Size.Empty
                    : TextRenderer.MeasureText(g, _subtitle, Theme.Small, new Size((int)textWidth, 1000), flags);
                float total = titleSize.Height + (subSize.Height > 0 ? subSize.Height + 4 : 0);
                float ty = r.Y + (r.Height - total) / 2;
                TextRenderer.DrawText(g, Text, TitleFont, new Rectangle((int)x, (int)ty, (int)textWidth, titleSize.Height), textColor, flags);
                if (subSize.Height > 0)
                    TextRenderer.DrawText(g, _subtitle, Theme.Small, new Rectangle((int)x, (int)(ty + titleSize.Height + 4), (int)textWidth, subSize.Height), faded, flags);
                return;
            }

            // product card: title, small subtitle, price, stock bar
            TextRenderer.DrawText(g, Text, TitleFont, new Rectangle((int)x, (int)y, (int)textWidth, 24), textColor,
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            if (_subtitle.Length > 0)
                TextRenderer.DrawText(g, _subtitle, Theme.Small, new Point((int)x, (int)y + 22), faded, TextFormatFlags.NoPrefix);
            if (_badge.Length > 0)
            {
                using (var f = new Font("Segoe UI", 14F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _badge, f, new Point((int)x - 2, (int)(r.Bottom - pad - (_bar >= 0 ? 52 : 30))),
                        Enabled ? Theme.Darken(accent, .1f) : Theme.TextGrey, TextFormatFlags.NoPrefix);
            }
            if (_bar >= 0)
            {
                float by = r.Bottom - pad - 6;
                var track = new RectangleF(x, by, r.Width - 2 * pad, 6);
                using (var path = Theme.RoundedPath(track, 3)) using (var b = new SolidBrush(Color.FromArgb(238, 232, 226))) g.FillPath(b, path);
                float w = Math.Max(Math.Min(_bar, 1f) * track.Width, _bar > 0 ? 6 : 0);
                if (w > 0)
                    using (var path = Theme.RoundedPath(new RectangleF(track.X, track.Y, w, track.Height), 3))
                    using (var b = new SolidBrush(Enabled ? BarColor : Theme.Red)) g.FillPath(b, path);
                if (_barText.Length > 0)
                    TextRenderer.DrawText(g, _barText, Theme.Small, new Rectangle((int)x, (int)by - 20, (int)track.Width, 18),
                        Enabled ? Theme.TextGrey : Theme.Red, TextFormatFlags.Right | TextFormatFlags.NoPrefix);
            }
        }
    }

    // ===================================================================== KPI label

    /// <summary>
    /// A Label whose text is "caption\nvalue": drawn as a white card with a colored left
    /// strip, small grey caption and a big value. The form code only sets Text.
    /// </summary>
    public class KpiLabel : Label
    {
        public KpiLabel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public Color Accent { get; set; } = Theme.Caramel;
        public IconType Icon { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var background = new SolidBrush(Parent?.BackColor ?? Theme.Cream)) g.FillRectangle(background, ClientRectangle);
            var r = new RectangleF(1, 1, Width - 3, Height - 4);
            using (var shadow = Theme.RoundedPath(new RectangleF(r.X, r.Y + 2, r.Width, r.Height), 12))
            using (var gb = new SolidBrush(Color.FromArgb(18, 62, 39, 35))) g.FillPath(gb, shadow);
            using (var path = Theme.RoundedPath(r, 12))
            {
                using (var b = new SolidBrush(Theme.Card)) g.FillPath(b, path);
                var old = g.Clip;
                g.SetClip(path, CombineMode.Intersect);
                using (var b = new SolidBrush(Accent)) g.FillRectangle(b, r.X, r.Y, 5, r.Height);
                g.Clip = old;
                using (var p = new Pen(Theme.Border)) g.DrawPath(p, path);
            }

            string[] parts = (Text ?? "").Split('\n');
            int x = 20;
            if (Icon != IconType.None)
            {
                var circle = new RectangleF(Width - 50, (Height - 36) / 2f - 1, 36, 36);
                using (var b = new SolidBrush(Theme.Lighten(Accent, .85f))) g.FillEllipse(b, circle);
                circle.Inflate(-9, -9);
                IconPainter.Draw(g, Icon, circle, Accent);
            }
            TextRenderer.DrawText(g, parts[0], Theme.Small, new Point(x, 10), Theme.TextGrey, TextFormatFlags.NoPrefix);
            if (parts.Length > 1)
                using (var f = new Font("Segoe UI", 15F, FontStyle.Bold))
                    TextRenderer.DrawText(g, parts[1], f, new Point(x - 2, 28), Theme.Espresso, TextFormatFlags.NoPrefix);
        }
    }
}

namespace CafeStockTracker.Forms
{
    /// <summary>Rounded status pill: BackColor = fill, ForeColor = text and icon.</summary>
    public class StatusPill : Label
    {
        public StatusPill()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public IconType Icon { get; set; } = IconType.Check;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var background = new SolidBrush(Parent?.BackColor ?? Theme.Cream)) g.FillRectangle(background, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Theme.RoundedPath(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Height / 2f))
            using (var b = new SolidBrush(BackColor))
            using (var p = new Pen(Theme.Lighten(ForeColor, .7f)))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int iconSize = Height - 18;
            IconPainter.Draw(e.Graphics, Icon, new RectangleF(16, 9, iconSize, iconSize), ForeColor, 2f);
            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(iconSize + 26, 0, Width - iconSize - 40, Height), ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
