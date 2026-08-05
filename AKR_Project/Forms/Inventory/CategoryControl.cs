using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.Inventory
{
    public class CategoryControl : UserControl
    {
        private readonly InventoryService _service = new();
        private DataGridView dgvCats = null!;
        private TextBox txtCatName = null!;
        private Button btnSaveCat = null!;
        private int _editingId = 0;

        private bool _isClearing = false;

        public CategoryControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadCategories();
            this.Load += (s, e) => ClearInput();
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // Title
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Split layout
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));   // Spacer

            // Title
            root.Controls.Add(new Label
            {
                Text = "🏷️  Category Management",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Split Panel
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); // Left: List
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40)); // Right: CRUD
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            split.Controls.Add(BuildListPanel(), 0, 0);
            split.Controls.Add(BuildCrudPanel(), 1, 0);

            root.Controls.Add(split, 0, 1);

            this.Controls.Add(root);
        }

        private Panel BuildListPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 0, 8, 0) };

            dgvCats = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(22, 30, 58),
                GridColor = Color.FromArgb(35, 50, 85),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10f),
                RowTemplate = { Height = 36 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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

            dgvCats.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", FillWeight = 20 });
            dgvCats.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Category Name", FillWeight = 80 });

            dgvCats.SelectionChanged += DgvCats_SelectionChanged;

            pnl.Controls.Add(dgvCats);
            return pnl;
        }

        private Panel BuildCrudPanel()
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Padding = new Padding(12),
                Margin = new Padding(6, 0, 0, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(142, 68, 173) });

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.Transparent
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Label Category Name
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // TextBox
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // Buttons Add / Update
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // Delete and Clear
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Spacer

            tbl.Controls.Add(new Label { Text = "🏷️  Manage Category", Font = new Font("Segoe UI Black", 12f, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            tbl.Controls.Add(new Label { Text = "CATEGORY NAME", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);

            txtCatName = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter category name",
                Margin = new Padding(0, 4, 0, 0)
            };
            tbl.Controls.Add(txtCatName, 0, 2);

            btnSaveCat = MakeBtn("➕  Add Category", Color.FromArgb(39, 174, 96));
            btnSaveCat.Click += BtnSaveCat_Click;
            tbl.Controls.Add(btnSaveCat, 0, 3);

            var flowActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };

            var btnDelete = MakeBtn("🗑️ Delete", Color.FromArgb(192, 57, 43), false);
            btnDelete.Size = new Size(110, 34);
            btnDelete.Click += BtnDelete_Click;

            var btnClear = MakeBtn("✖ Clear", Color.FromArgb(52, 73, 94), false);
            btnClear.Size = new Size(110, 34);
            btnClear.Click += (s, e) => ClearInput();

            flowActions.Controls.AddRange(new Control[] { btnDelete, btnClear });
            tbl.Controls.Add(flowActions, 0, 4);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Button MakeBtn(string text, Color color, bool dockFill = true)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 9.5f),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 4, 6, 0),
                Dock = dockFill ? DockStyle.Fill : DockStyle.None,
                Height = 36
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        private void LoadCategories()
        {
            dgvCats.Rows.Clear();
            foreach (var cat in _service.GetAllCategories())
                dgvCats.Rows.Add(cat.CategoryId, cat.CategoryName);
        }

        private void DgvCats_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isClearing) return;
            if (dgvCats.SelectedRows.Count == 0)
            {
                _editingId = 0;
                txtCatName.Text = "";
                btnSaveCat.Text = "➕  Add Category";
                btnSaveCat.BackColor = Color.FromArgb(39, 174, 96);
                return;
            }
            _editingId = (int)dgvCats.SelectedRows[0].Cells["colId"].Value;
            txtCatName.Text = dgvCats.SelectedRows[0].Cells["colName"].Value?.ToString() ?? "";
            btnSaveCat.Text = "💾  Update Category";
            btnSaveCat.BackColor = Color.FromArgb(41, 128, 185);
        }

        private void BtnSaveCat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCatName.Text))
            {
                MessageBox.Show("Please enter a category name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
            if (_isClearing) return;
            _isClearing = true;
            try
            {
                txtCatName.Clear();
                _editingId = 0;
                btnSaveCat.Text = "➕  Add Category";
                btnSaveCat.BackColor = Color.FromArgb(39, 174, 96);
                dgvCats.ClearSelection();
            }
            finally
            {
                _isClearing = false;
            }
        }
    }
}
