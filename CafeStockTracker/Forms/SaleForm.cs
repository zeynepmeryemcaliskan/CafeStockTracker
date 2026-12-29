using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Logic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// Screen 2: product buttons, cart, total, complete sale.
    /// It SUBSCRIBES to SaleService.CriticalStock and shows a warning banner.
    /// </summary>
    public partial class SaleForm : Form
    {
        private readonly Staff _staff;
        private readonly SaleService _service = new SaleService();
        private readonly BindingList<SaleLine> _cart = new BindingList<SaleLine>();
        private readonly List<RawMaterial> _lastWarnings = new List<RawMaterial>();

        private List<Product> _products = new List<Product>();
        private string _category;   // null = all categories (filter chips)
        private Dictionary<int, RawMaterial> _stock = new Dictionary<int, RawMaterial>();

        public SaleForm(Staff staff)
        {
            InitializeComponent();
            _staff = staff;
            headerBand.Subtitle = staff.RoleName + ": " + staff.FullName + "  ·  " +
                DateTime.Now.ToString("dddd, d MMMM yyyy", new CultureInfo("en-GB"));

            dgvCart.AutoGenerateColumns = false;
            dgvCart.DataSource = _cart;

            // subscribe: from now on the service calls Service_CriticalStock
            _service.CriticalStock += Service_CriticalStock;
        }

        private void SaleForm_Load(object sender, EventArgs e)
        {
            ReloadData();
            CartChanged();
            btnComplete_EnabledChanged(this, EventArgs.Empty);
            ShowCurrentCritical();
        }

        private void SaleForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _service.CriticalStock -= Service_CriticalStock;   // unsubscribe: good habit
        }

        // ------------------------------------------------------------ data

        private void ReloadData()
        {
            try
            {
                _products = ProductRepo.GetAll();
                _stock = RawMaterialRepo.GetAll().ToDictionary(h => h.Id);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read sales screen data", ex);
                MessageBox.Show("Could not read data: " + ex.Message, "Sales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DrawCategoryChips();
            DrawProductCards();
        }

        /// <summary>
        /// Removes the old chips/cards and frees them. Controls.Clear() alone only takes them off the panel:
        /// every card keeps its window handle until Dispose, so each refresh would leak handles.
        /// Dispose runs a moment later (BeginInvoke), because the clicked chip itself is among the old controls.
        /// </summary>
        private void DisposeOldControls(Control panel)
        {
            Control[] oldOnes = panel.Controls.Cast<Control>().ToArray();
            panel.Controls.Clear();
            foreach (Control c in oldOnes) toolTip1.SetToolTip(c, null);
            if (oldOnes.Length == 0) return;
            if (IsHandleCreated) BeginInvoke((Action)(() => { foreach (Control c in oldOnes) c.Dispose(); }));
            else foreach (Control c in oldOnes) c.Dispose();
        }

        /// <summary>"All" + one chip per category; the selected chip is filled.</summary>
        private void DrawCategoryChips()
        {
            var categories = new List<string> { null };
            categories.AddRange(_products.Select(u => u.Category).Distinct().OrderBy(k => k));
            if (_category != null && !categories.Contains(_category)) _category = null;

            flpCategories.SuspendLayout();
            DisposeOldControls(flpCategories);
            foreach (string k in categories)
            {
                int qty = k == null ? _products.Count : _products.Count(u => u.Category == k);
                var b = new Button
                {
                    Text = (k ?? "All") + "  " + qty,
                    Tag = k,
                    AutoSize = true,
                    Height = 34,
                    Padding = new Padding(10, 0, 10, 0),
                    Margin = new Padding(0, 0, 8, 0),
                };
                if (k == _category) Theme.StyleButton(b, k == null ? Theme.Espresso : Theme.CategoryColor(k));
                else Theme.SecondaryButton(b);
                b.Click += (o, e) => { _category = (string)((Button)o).Tag; DrawCategoryChips(); DrawProductCards(); };
                flpCategories.Controls.Add(b);
            }
            flpCategories.ResumeLayout();
        }

        /// <summary>One card per product, created at run time (dynamic controls).</summary>
        private void DrawProductCards()
        {
            pnlProducts.SuspendLayout();
            DisposeOldControls(pnlProducts);
            foreach (Product u in _products.Where(x => _category == null || x.Category == _category))
            {
                int makeable = u.MakeableCount(_stock);
                Color color = Theme.CategoryIcon(u.Category, out IconType icon);
                var b = new CardButton
                {
                    Width = 182,
                    Height = 150,
                    Margin = new Padding(6),
                    Tag = u,   // the card carries its product
                    Text = u.Name,
                    Subtitle = u.Category,
                    Badge = $"{u.Price:0.00} TL",
                    Icon = icon,
                    Accent = color,
                    Enabled = makeable > 0,
                };
                if (makeable != int.MaxValue)
                {
                    // stock bar: full at 40 or more; amber at 10 or less, red at 3 or less
                    b.Bar = Math.Min(1f, makeable / 40f);
                    b.BarColor = makeable <= 3 ? Theme.Red : makeable <= 10 ? Theme.Orange : Theme.Green;
                    b.BarText = makeable > 0 ? $"{makeable} can be made" : "Out of stock";
                }
                b.Click += ProductCard_Click;   // one handler for every product card
                toolTip1.SetToolTip(b, u.Category + " · " + string.Join(", ", u.Recipe));
                pnlProducts.Controls.Add(b);
            }
            pnlProducts.ResumeLayout();
        }

        // ------------------------------------------------------------ cart

        private void ProductCard_Click(object sender, EventArgs e)
        {
            var product = (Product)((Control)sender).Tag;
            AddToCart(product);
        }

        private void AddToCart(Product product)
        {
            if (!StockIsEnough(product, 1))
            {
                SystemSounds.Exclamation.Play();
                MessageBox.Show($"{product.Name}: not enough stock. It cannot be made together with the items already in the cart.",
                    "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaleLine line = _cart.FirstOrDefault(d => d.Product.Id == product.Id);
            if (line == null)
                _cart.Add(new SaleLine { Product = product, Quantity = 1, UnitPrice = product.Price });
            else
                line.Quantity++;

            CartChanged();
        }

        /// <summary>
        /// Would the cart + "extraQty" more of this product still fit in the stock?
        /// Different products share raw materials (latte and cappuccino both use milk),
        /// so the need of the WHOLE cart is summed per raw material.
        /// </summary>
        private bool StockIsEnough(Product toAdd, int extraQty)
        {
            var need = new Dictionary<int, double>();
            void Add(Product u, int qty)
            {
                foreach (RecipeItem k in u.Recipe)
                {
                    need.TryGetValue(k.RawMaterialId, out double o);
                    need[k.RawMaterialId] = o + k.Amount * qty;
                }
            }
            foreach (SaleLine d in _cart) Add(d.Product, d.Quantity);
            Add(toAdd, extraQty);

            return need.All(kv => _stock.TryGetValue(kv.Key, out RawMaterial h) && h.CurrentAmount >= kv.Value);
        }

        private SaleLine SelectedLine =>
            dgvCart.CurrentRow?.DataBoundItem as SaleLine;

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (SelectedLine != null) AddToCart(SelectedLine.Product);
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            SaleLine s = SelectedLine;
            if (s == null) return;
            if (s.Quantity > 1) s.Quantity--;
            else _cart.Remove(s);
            CartChanged();
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            SaleLine s = SelectedLine;
            if (s == null) return;
            _cart.Remove(s);
            CartChanged();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Clear the cart?", "Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;
            _cart.Clear();
            CartChanged();
        }

        private void CartChanged()
        {
            _cart.ResetBindings();   // Quantity changed inside an item -> redraw the grid
            decimal total = _cart.Sum(d => d.Subtotal);
            lblTotal.Text = $"{total:0.00} TL";
            int qty = _cart.Sum(d => d.Quantity);
            lblCartCount.Text = qty == 0 ? "empty" : $"{qty} items · {_cart.Count} lines";
            lblEmpty.Visible = _cart.Count == 0;
            btnComplete.Enabled = _cart.Count > 0;
        }

        // ------------------------------------------------------------ sale

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            decimal total = _cart.Sum(d => d.Subtotal);

            _lastWarnings.Clear();
            try
            {
                int saleId = _service.CompleteSale(_cart.ToList(), _staff);
                _cart.Clear();
                CartChanged();
                lblLastSale.Text = $"Sale #{saleId} completed — {total:0.00} TL ({DateTime.Now:HH:mm})";
                lblLastSale.Visible = true;
            }
            catch (InsufficientStockException ex)
            {
                // the transaction rolled back: no receipt, no stock change
                Logger.Error("Sale cancelled (insufficient stock)", ex);
                MessageBox.Show(ex.Message + "\n\nThe sale was not saved.", "Insufficient Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not save the sale", ex);
                MessageBox.Show("Could not save the sale: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ReloadData();

            if (_lastWarnings.Count > 0) ShowWarning(_lastWarnings, true);
        }

        /// <summary>
        /// Event handler: called BY the service, once per critical raw material.
        /// The signature matches the CriticalStockHandler delegate.
        /// </summary>
        private void Service_CriticalStock(object sender, RawMaterial material)
        {
            _lastWarnings.Add(material);
        }

        private void ShowCurrentCritical()
        {
            var criticals = _stock.Values.Where(h => h.IsCritical).ToList();
            if (criticals.Count > 0) ShowWarning(criticals, false);
        }

        private void ShowWarning(List<RawMaterial> list, bool withSound)
        {
            lblWarning.Text = "CRITICAL STOCK:  " + string.Join("  ·  ",
                list.Select(h => $"{h.Name} {h.CurrentAmount:0.##} {h.Unit.Symbol()} (critical {h.CriticalLevel:0.##})"));
            pnlWarning.Visible = true;
            if (withSound) SystemSounds.Exclamation.Play();
        }

        private void btnCloseWarning_Click(object sender, EventArgs e) => pnlWarning.Visible = false;

        // ------------------------------------------------------------ drawing

        private void pnlWarning_Paint(object sender, PaintEventArgs e)
        {
            using (var b = new SolidBrush(Theme.Red)) e.Graphics.FillRectangle(b, 0, 0, 5, pnlWarning.Height);
            IconPainter.Draw(e.Graphics, IconType.Warning, new RectangleF(18, 12, 24, 24), Theme.Red, 2.2f);
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {
            using (var p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, 0, 0, pnlRight.Height);
        }

        /// <summary>A disabled flat button keeps its color in WinForms, so grey it out by hand.</summary>
        private void btnComplete_EnabledChanged(object sender, EventArgs e)
        {
            btnComplete.BackColor = btnComplete.Enabled ? Theme.Green : Theme.Disabled;
        }
    }
}
