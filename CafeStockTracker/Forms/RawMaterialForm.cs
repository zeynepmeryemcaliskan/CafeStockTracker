using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CafeStockTracker.Data;
using CafeStockTracker.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockTracker.Forms
{
    /// <summary>
    /// Screen 4: raw material stock — current amount, unit, critical level,
    /// stock entry and the movement history of the selected material.
    /// Rows at or below the critical level are painted red.
    /// </summary>
    public partial class RawMaterialForm : Form
    {
        private List<RawMaterial> _list = new List<RawMaterial>();
        private RawMaterial _selected;   // null = new raw material
        private bool _loading;

        public RawMaterialForm()
        {
            InitializeComponent();
            Theme.AddHeaderBand(this, lblTitle, "Raw materials in storage, critical levels and stock entry", IconType.Box);
            cmbUnit.DataSource = Enum.GetValues(typeof(Unit));   // enum -> ComboBox
        }

        private void RawMaterialForm_Load(object sender, EventArgs e)
        {
            LoadData();
            NewRawMaterial();
        }

        private void LoadData(int? selectedId = null)
        {
            try
            {
                _list = RawMaterialRepo.GetAll();
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read raw materials", ex);
                MessageBox.Show("Could not read raw materials: " + ex.Message, "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _loading = true;
            dgvRawMaterials.Rows.Clear();
            foreach (RawMaterial h in _list)
            {
                int i = dgvRawMaterials.Rows.Add(h.Name, h.Unit.Symbol(), h.CurrentAmount.ToString("0.##"),
                    h.CriticalLevel.ToString("0.##"), h.IsCritical ? "⚠ CRITICAL" : "OK");
                DataGridViewRow r = dgvRawMaterials.Rows[i];
                r.Tag = h;
                if (h.IsCritical)
                {
                    r.DefaultCellStyle.BackColor = Theme.RedLight;
                    r.DefaultCellStyle.ForeColor = Theme.Red;
                }
            }
            dgvRawMaterials.ClearSelection();
            _loading = false;

            int criticalCount = _list.Count(h => h.IsCritical);
            lblSummary.Text = $"{_list.Count} raw materials · {criticalCount} at critical level";

            if (selectedId != null)
            {
                foreach (DataGridViewRow r in dgvRawMaterials.Rows)
                    if (((RawMaterial)r.Tag).Id == selectedId) { r.Selected = true; dgvRawMaterials.CurrentCell = r.Cells[0]; }
            }
        }

        private void dgvRawMaterials_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading || dgvRawMaterials.SelectedRows.Count == 0) return;
            _selected = (RawMaterial)dgvRawMaterials.SelectedRows[0].Tag;
            txtName.Text = _selected.Name;
            cmbUnit.SelectedItem = _selected.Unit;
            nudCritical.Value = (decimal)_selected.CriticalLevel;
            grpDetails.Text = "Edit: " + _selected.Name;
            grpStockEntry.Enabled = true;
            grpStockEntry.Text = "Stock Entry: " + _selected.Name;
            lblEntryUnit.Text = _selected.Unit.Symbol();
            btnDelete.Enabled = true;
            errorProvider1.Clear();
            LockUnitIfInUse();
            ShowMovements();
        }

        /// <summary>
        /// Recipes and stock amounts are stored in the unit of the raw material. Changing ml to g later
        /// would make them wrong, so the unit is locked once the raw material is in use.
        /// </summary>
        private void LockUnitIfInUse()
        {
            cmbUnit.Enabled = false;   // stays locked if the check fails
            try
            {
                cmbUnit.Enabled = !RawMaterialRepo.IsInUse(_selected.Id);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not check if the raw material is in use", ex);
            }
        }

        private void ShowMovements()
        {
            try
            {
                dgvMovements.DataSource = RawMaterialRepo.Movements(_selected.Id);
                if (dgvMovements.Columns.Count > 0) dgvMovements.Columns[0].FillWeight = 160;
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not read stock movements", ex);
            }
        }

        private void NewRawMaterial()
        {
            _selected = null;
            dgvRawMaterials.ClearSelection();
            txtName.Clear();
            cmbUnit.SelectedItem = Unit.Gram;
            cmbUnit.Enabled = true;
            nudCritical.Value = 0;
            grpDetails.Text = "New Raw Material";
            grpStockEntry.Enabled = false;
            grpStockEntry.Text = "Stock Entry (select a raw material first)";
            btnDelete.Enabled = false;
            dgvMovements.DataSource = null;
            errorProvider1.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e) => NewRawMaterial();

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                errorProvider1.SetError(txtName, "Raw material name is required.");
                return;
            }
            if (_list.Any(h => h.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase) && h.Id != _selected?.Id))
            {
                errorProvider1.SetError(txtName, "A raw material with this name already exists.");
                return;
            }

            var h2 = new RawMaterial
            {
                Id = _selected?.Id ?? 0,
                Name = name,
                Unit = (Unit)cmbUnit.SelectedItem,
                CriticalLevel = (double)nudCritical.Value,
            };
            try
            {
                if (_selected == null) h2.Id = RawMaterialRepo.Add(h2);
                else RawMaterialRepo.Update(h2);
                Logger.Info("Raw material saved: " + name);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not save the raw material", ex);
                MessageBox.Show("Could not save: " + ex.Message, "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblStatus.Text = $"✔ {name} saved.";
            LoadData(h2.Id);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selected == null) return;
            try
            {
                if (RawMaterialRepo.IsInUse(_selected.Id))
                {
                    MessageBox.Show($"'{_selected.Name}' is used in a recipe or has stock history; it cannot be deleted.\n" +
                                    "Remove it from those recipes first.", "Cannot Delete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show($"Delete '{_selected.Name}'?", "Delete Raw Material",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                RawMaterialRepo.Delete(_selected.Id);
                Logger.Info("Raw material deleted: " + _selected.Name);
            }
            catch (SqliteException ex)
            {
                Logger.Error("Could not delete the raw material", ex);
                MessageBox.Show("Could not delete: " + ex.Message, "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblStatus.Text = "✔ Deleted.";
            LoadData();
            NewRawMaterial();
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (_selected == null) return;
            double amount = (double)nudEntry.Value;
            if (amount <= 0)
            {
                errorProvider1.SetError(nudEntry, "Entry amount must be greater than zero.");
                return;
            }
            errorProvider1.SetError(nudEntry, "");
            int id = _selected.Id;
            string name = _selected.Name;
            try
            {
                RawMaterialRepo.AddStock(id, amount, txtNote.Text.Trim());
                Logger.Info($"Stock entry: {name} +{amount}");
            }
            catch (Exception ex) when (ex is SqliteException || ex is InvalidOperationException)
            {
                Logger.Error("Stock entry failed", ex);
                MessageBox.Show("Stock entry failed: " + ex.Message, "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblStatus.Text = $"✔ {name}: +{amount:0.##} {lblEntryUnit.Text} added to stock.";
            nudEntry.Value = 0;
            txtNote.Clear();
            LoadData(id);
        }
    }
}
