using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.Inventory
{
    public class CategoryDialog : Form
    {
        private readonly InventoryService _service;
        private DataGridView dgvCats = null!;
        private TextBox txtCatName = null!;
        private Button btnSaveCat = null!;
        private int _editingId = 0;

        public CategoryDialog(InventoryService service)
        {
            _service = service;
            BuildUI();
            LoadCategories();
        }

        private void BuildUI()
        {
            this.Text = "🏷️  Manage Categories";
            this.Size = new Size(500, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(22, 30, 58);
            this.Font = new Font("Segoe UI", 10f);

            var lblHeader = new Label
            {
                Text = "Product Categories",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(20, 20)
            };

            // Categories grid
            dgvCats = new DataGridView
            {
                Location = new Point(20, 70), Size = new Size(440, 280),
                BackgroundColor = Color.FromArgb(18, 26, 50),
                GridColor = Color.FromArgb(35, 50, 85),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10.5f),
                RowTemplate = { Height = 36 }
            };
            dgvCats.DefaultCellStyle.BackColor = Color.FromArgb(22, 30, 58);
            dgvCats.DefaultCellStyle.ForeColor = Color.White;
            dgvCats.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgvCats.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCats.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 22, 50);
            dgvCats.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 160, 255);
            dgvCats.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgvCats.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCats.EnableHeadersVisualStyles = false;
            dgvCats.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId",   HeaderText = "ID",   Width = 60  });
            dgvCats.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Category Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCats.SelectionChanged += DgvCats_SelectionChanged;

            // Input section
            var lblCatName = new Label
            {
                Text = "CATEGORY NAME",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220), AutoSize = true, Location = new Point(20, 370)
            };

            txtCatName = new TextBox
            {
                Location = new Point(20, 390), Size = new Size(310, 32),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Enter category name"
            };

            btnSaveCat = new Button
            {
                Text = "➕  Add", Location = new Point(345, 390), Size = new Size(115, 32),
                Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSaveCat.FlatAppearance.BorderSize = 0;
            btnSaveCat.Click += BtnSaveCat_Click;

            var btnDelete = new Button
            {
                Text = "🗑️  Delete Selected", Location = new Point(20, 440), Size = new Size(200, 36),
                Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            var btnClear = new Button
            {
                Text = "✖  Clear", Location = new Point(240, 440), Size = new Size(110, 36),
                Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearInput();

            var btnClose = new Button
            {
                Text = "✔  Done", Location = new Point(365, 440), Size = new Size(95, 36),
                Font = new Font("Segoe UI", 10f), BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            btnClose.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            {
                lblHeader, dgvCats, lblCatName, txtCatName,
                btnSaveCat, btnDelete, btnClear, btnClose
            });
        }

        private void LoadCategories()
        {
            dgvCats.Rows.Clear();
            foreach (var cat in _service.GetAllCategories())
                dgvCats.Rows.Add(cat.CategoryId, cat.CategoryName);
        }

        private void DgvCats_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCats.SelectedRows.Count == 0) return;
            _editingId = (int)dgvCats.SelectedRows[0].Cells["colId"].Value;
            txtCatName.Text = dgvCats.SelectedRows[0].Cells["colName"].Value.ToString();
            btnSaveCat.Text = "💾  Update";
            btnSaveCat.BackColor = Color.FromArgb(41, 128, 185);
        }

        private void BtnSaveCat_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0)
            {
                var (ok, msg) = _service.AddCategory(txtCatName.Text);
                if (!ok) { MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            else
            {
                var (ok, msg) = _service.UpdateCategory(_editingId, txtCatName.Text);
                if (!ok) { MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            LoadCategories();
            ClearInput();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a category.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var confirm = MessageBox.Show("Delete this category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            var (ok, msg) = _service.DeleteCategory(_editingId);
            if (ok) { LoadCategories(); ClearInput(); }
            else MessageBox.Show(msg, "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearInput()
        {
            txtCatName.Clear();
            _editingId = 0;
            btnSaveCat.Text = "➕  Add";
            btnSaveCat.BackColor = Color.FromArgb(39, 174, 96);
            dgvCats.ClearSelection();
        }
    }
}
