using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Logic;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// Screen 3: products and their recipes. Left: product list. Right: the selected
    /// product's fields and recipe lines (raw material + amount).
    /// </summary>
    public partial class ProductForm : Form
    {
        private List<Product> _products = new List<Product>();
        private Dictionary<int, RawMaterial> _stock = new Dictionary<int, RawMaterial>();

        /// <summary>Product being edited; null = a new product.</summary>
        private Product _selected;

        /// <summary>Working copy of the recipe; saved only when "Save" is pressed.</summary>
        private readonly List<RecipeItem> _recipe = new List<RecipeItem>();

        private bool _loading;

        public ProductForm()
        {
            InitializeComponent();
            Theme.AddHeaderBand(this, lblTitle, "Menu items, prices and per-item recipes", IconType.Recipe);
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadData();
            NewProduct();
        }

        private void LoadData(int? selectedId = null)
        {
            try
            {
                _products = ProductRepo.GetAll();
                _stock = RawMaterialRepo.GetAll().ToDictionary(h => h.Id);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read products", ex);
                MessageBox.Show("Could not read products: " + ex.Message, "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _loading = true;
            dgvProducts.Rows.Clear();
            foreach (Product u in _products)
            {
                int y = u.MakeableCount(_stock);
                int i = dgvProducts.Rows.Add(u.Name, u.Category, u.Price.ToString("0.00"),
                    y == int.MaxValue ? "-" : y.ToString());
                dgvProducts.Rows[i].Tag = u;
            }
            dgvProducts.ClearSelection();

            cmbCategory.Items.Clear();
            foreach (string k in _products.Select(u => u.Category).Concat(new[] { "Coffee", "Tea", "Dessert" }).Distinct().OrderBy(k => k))
                cmbCategory.Items.Add(k);

            cmbRawMaterial.DataSource = _stock.Values.OrderBy(h => h.Name).ToList();
            _loading = false;

            if (selectedId != null)
            {
                foreach (DataGridViewRow r in dgvProducts.Rows)
                {
                    if (((Product)r.Tag).Id == selectedId) { r.Selected = true; dgvProducts.CurrentCell = r.Cells[0]; }
                }
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading || dgvProducts.SelectedRows.Count == 0) return;
            _selected = (Product)dgvProducts.SelectedRows[0].Tag;
            txtName.Text = _selected.Name;
            cmbCategory.Text = _selected.Category;
            txtPrice.Text = _selected.Price.ToString("0.00");
            _recipe.Clear();
            _recipe.AddRange(_selected.Recipe);   // struct values are COPIED into our list
            ShowRecipe();
            grpProduct.Text = "Edit Product: " + _selected.Name;
            btnDelete.Enabled = true;
            errorProvider1.Clear();
        }

        private void NewProduct()
        {
            _selected = null;
            dgvProducts.ClearSelection();
            txtName.Clear();
            cmbCategory.Text = "Coffee";
            txtPrice.Clear();
            _recipe.Clear();
            ShowRecipe();
            grpProduct.Text = "New Product";
            btnDelete.Enabled = false;
            errorProvider1.Clear();
            txtName.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e) => NewProduct();

        // ------------------------------------------------------------ recipe lines

        private void ShowRecipe()
        {
            dgvRecipe.Rows.Clear();
            foreach (RecipeItem k in _recipe)
                dgvRecipe.Rows.Add(k.RawMaterialName, k.Amount.ToString("0.##"), k.Unit.Symbol());
        }

        private void cmbRawMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRawMaterial.SelectedItem is RawMaterial h) lblUnit.Text = h.Unit.Symbol();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!(cmbRawMaterial.SelectedItem is RawMaterial h)) return;
            double amount = (double)nudAmount.Value;
            if (amount <= 0)
            {
                errorProvider1.SetError(nudAmount, "Amount must be greater than zero.");
                return;
            }
            errorProvider1.SetError(nudAmount, "");

            // a struct is readonly: to "change" the amount we remove the old value
            // and add a new one. The same raw material may appear only once.
            int i = _recipe.FindIndex(k => k.RawMaterialId == h.Id);
            var newItem = new RecipeItem(h.Id, h.Name, h.Unit, amount);
            if (i >= 0) _recipe[i] = newItem; else _recipe.Add(newItem);
            ShowRecipe();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvRecipe.CurrentRow == null) return;
            _recipe.RemoveAt(dgvRecipe.CurrentRow.Index);
            ShowRecipe();
        }

        // ------------------------------------------------------------ save / delete

        private bool ValidateInput(out decimal price)
        {
            errorProvider1.Clear();
            bool ok = true;
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                errorProvider1.SetError(txtName, "Product name is required.");
                ok = false;
            }
            else if (_products.Any(u => u.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase) && u.Id != _selected?.Id))
            {
                errorProvider1.SetError(txtName, "A product with this name already exists.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                errorProvider1.SetError(cmbCategory, "Choose or type a category.");
                ok = false;
            }
            if (!Validation.TryReadPrice(txtPrice.Text, out price))
            {
                errorProvider1.SetError(txtPrice, "Enter a valid price (e.g. 65 or 65.50).");
                ok = false;
            }
            if (_recipe.Count == 0)
            {
                errorProvider1.SetError(dgvRecipe, "Add at least one raw material to the recipe.");
                ok = false;
            }
            return ok;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            var u = new Product
            {
                Id = _selected?.Id ?? 0,
                Name = txtName.Text.Trim(),
                Category = cmbCategory.Text.Trim(),
                Price = price,
            };
            u.Recipe.AddRange(_recipe);

            try
            {
                if (_selected == null)
                {
                    u.Id = ProductRepo.Add(u);
                    Logger.Info("Product added: " + u.Name);
                }
                else
                {
                    ProductRepo.Update(u);
                    Logger.Info("Product updated: " + u.Name);
                }
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19 && _selected != null)
            {
                // 19 = constraint: renamed to the name of a hidden product (names are UNIQUE)
                Logger.Error("Product name already used by a hidden product", ex);
                errorProvider1.SetError(txtName, "This name belongs to a deleted product. Choose another name.");
                return;
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not save the product", ex);
                MessageBox.Show("Could not save the product: " + ex.Message, "Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblStatus.Text = $"✔ {u.Name} saved.";
            LoadData(u.Id);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selected == null) return;
            if (MessageBox.Show($"Delete '{_selected.Name}'?", "Delete Product",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                bool fullyDeleted = ProductRepo.Delete(_selected.Id);
                lblStatus.Text = fullyDeleted
                    ? $"✔ {_selected.Name} deleted."
                    : $"✔ {_selected.Name} removed from the menu (past sales stay in the reports).";
                Logger.Info("Product deleted/hidden: " + _selected.Name);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not delete the product", ex);
                MessageBox.Show("Could not delete the product: " + ex.Message, "Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadData();
            NewProduct();
        }
    }
}
