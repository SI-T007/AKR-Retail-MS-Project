using AKR_Project.Models;
using AKR_Project.Services;
using AKR_Project.Forms;

namespace AKR_Project.Forms.Inventory
{
    public class InventoryControl : UserControl
    {
        private readonly InventoryService _service = new();
        private List<Product> _allProducts = new();

        private DataGridView dgvProducts = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbCategory = null!;
        private Label lblTotal = null!, lblLowStock = null!, lblOutOfStock = null!;

        public InventoryControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadCategories();
            LoadProducts();
        }

        // ─────────────────────────────────────────────────────────────────
        // LAYOUT  (Dock-based — no hardcoded X/Y pixel positions)
        // ─────────────────────────────────────────────────────────────────
        private void BuildLayout()
        {
            // ── OUTER TABLE: 3 rows (stats | toolbar | grid) ──────────────
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));   // stats row
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // toolbar row
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // grid fills rest

            tbl.Controls.Add(BuildStatsRow(),   0, 0);
            tbl.Controls.Add(BuildToolbarRow(), 0, 1);
            tbl.Controls.Add(BuildGrid(),       0, 2);

            this.Controls.Add(tbl);
        }

        // ── Row 0: Stats ──────────────────────────────────────────────────
        private Panel BuildStatsRow()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0)
            };

            flow.Controls.Add(MakeStatCard("Total Products", "❖", Color.FromArgb(41, 128, 185), out lblTotal));
            flow.Controls.Add(MakeStatCard("Low Stock",      "⚠",  Color.FromArgb(230, 126, 34), out lblLowStock));
            flow.Controls.Add(MakeStatCard("Out of Stock",   "✖",  Color.FromArgb(192, 57, 43),  out lblOutOfStock));

            pnl.Controls.Add(flow);
            return pnl;
        }

        // ── Row 1: Toolbar ────────────────────────────────────────────────
        private Panel BuildToolbarRow()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            // Left side: search + category (FlowLayout)
            var leftFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            var lblSearch = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI", 13f),
                ForeColor = Color.FromArgb(100, 140, 200),
                AutoSize = false,
                Size = new Size(30, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 6, 2, 0)
            };

            txtSearch = new TextBox
            {
                Width = 240, Height = 34,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = Color.FromArgb(30, 42, 80),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search products...",
                Margin = new Padding(0, 6, 8, 0)
            };
            txtSearch.TextChanged += (s, e) => LoadProducts();

            var lblCat = new Label
            {
                Text = "Category:",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(140, 180, 255),
                AutoSize = false,
                Size = new Size(72, 34),
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0, 6, 4, 0)
            };

            cmbCategory = new ComboBox
            {
                Width = 170, Height = 34,
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.FromArgb(30, 42, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 6, 0, 0)
            };
            cmbCategory.SelectedIndexChanged += (s, e) => LoadProducts();

            leftFlow.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblCat, cmbCategory });

            // Right side: action buttons (FlowLayout docked right)
            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            var btnAdd        = MakeToolBtn("➕  Add Product", Color.FromArgb(39, 174, 96));   btnAdd.Click        += BtnAdd_Click;
            var btnEdit       = MakeToolBtn("✏️  Edit",         Color.FromArgb(41, 128, 185));   btnEdit.Click       += BtnEdit_Click;
            var btnDelete     = MakeToolBtn("🗑️  Delete",       Color.FromArgb(192, 57, 43));    btnDelete.Click     += BtnDelete_Click;
            var btnRefresh    = MakeToolBtn("🔄  Refresh",      Color.FromArgb(52, 73, 94));     btnRefresh.Click    += (s,e) => { LoadCategories(); LoadProducts(); };
            var btnCategories = MakeToolBtn("🏷️  Categories",   Color.FromArgb(142, 68, 173));   btnCategories.Click += BtnCategories_Click;

            rightFlow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh, btnCategories });

            pnl.Controls.Add(rightFlow);
            pnl.Controls.Add(leftFlow);
            return pnl;
        }

        // ── Row 2: DataGridView ───────────────────────────────────────────
        private Panel BuildGrid()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(22, 30, 58),
                GridColor       = Color.FromArgb(35, 50, 85),
                BorderStyle     = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10f),
                RowTemplate = { Height = 36 },
                Cursor = Cursors.Hand,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Cell styles
            dgvProducts.DefaultCellStyle.BackColor          = Color.FromArgb(22, 30, 58);
            dgvProducts.DefaultCellStyle.ForeColor          = Color.White;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.DefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 65);

            // Header styles
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 22, 50);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 160, 255);
            dgvProducts.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI Semibold", 10f);
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding   = new Padding(4, 0, 0, 0);
            dgvProducts.ColumnHeadersHeight      = 42;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.EnableHeadersVisualStyles = false;

            // Columns  (FillWeight controls relative widths in AutoFill mode)
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colId",       HeaderText="ID",           FillWeight=5  });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colName",     HeaderText="Product Name", FillWeight=28 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colCategory", HeaderText="Category",     FillWeight=13 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colUnit",     HeaderText="Unit",         FillWeight=7  });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colStock",    HeaderText="Stock",        FillWeight=7  });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colMin",      HeaderText="Min Level",    FillWeight=8  });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colPurchase", HeaderText="Purchase Rs.", FillWeight=11 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colSale",     HeaderText="Sale Rs.",     FillWeight=11 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name="colStatus",   HeaderText="Status",       FillWeight=10 });

            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
            dgvProducts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnEdit_Click(s, e); };

            pnl.Controls.Add(dgvProducts);
            return pnl;
        }

        // ─────────────────────────────────────────────────────────────────
        // HELPER FACTORIES
        // ─────────────────────────────────────────────────────────────────
        private Panel MakeStatCard(string title, string icon, Color accent, out Label valueLabel)
        {
            var card = new Panel
            {
                Size = new Size(232, 80),
                BackColor = Color.FromArgb(22, 30, 58),
                Margin = new Padding(0, 0, 10, 10)
            };

            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            card.Controls.Add(bar);

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 6, 8, 6)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var lIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Symbol", 20f, FontStyle.Bold),
                ForeColor = accent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tbl.Controls.Add(lIcon, 0, 0);

            var rightTbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            rightTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            rightTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            };

            var lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 8.5f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft
            };

            rightTbl.Controls.Add(valueLabel, 0, 0);
            rightTbl.Controls.Add(lTitle, 0, 1);
            tbl.Controls.Add(rightTbl, 1, 0);

            card.Controls.Add(tbl);
            return card;
        }

        private Button MakeToolBtn(string text, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(148, 36),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 6, 6, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        // ─────────────────────────────────────────────────────────────────
        // DATA
        // ─────────────────────────────────────────────────────────────────
        private void LoadCategories()
        {
            int prevId = (cmbCategory.SelectedItem as ComboItem)?.Id ?? 0;
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new ComboItem("All Categories", 0));
            foreach (var cat in _service.GetAllCategories())
                cmbCategory.Items.Add(new ComboItem(cat.CategoryName, cat.CategoryId));

            // Restore previous selection if possible
            for (int i = 0; i < cmbCategory.Items.Count; i++)
                if ((cmbCategory.Items[i] as ComboItem)?.Id == prevId) { cmbCategory.SelectedIndex = i; return; }
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            string search = txtSearch.Text.Trim();
            int catId = (cmbCategory.SelectedItem as ComboItem)?.Id ?? 0;
            _allProducts = _service.GetAllProducts(search, catId);

            dgvProducts.Rows.Clear();
            foreach (var p in _allProducts)
            {
                string status = p.IsOutOfStock ? "Out of Stock"
                              : p.IsLowStock   ? "Low Stock"
                                               : "In Stock";
                dgvProducts.Rows.Add(
                    p.ProductId, p.Name, p.CategoryName, p.UnitType,
                    p.StockQuantity, p.MinStockLevel,
                    $"Rs. {p.PurchasePrice:N2}", $"Rs. {p.SalePrice:N2}", status);
            }

            lblTotal.Text      = _allProducts.Count.ToString();
            lblLowStock.Text   = _allProducts.Count(x => x.IsLowStock).ToString();
            lblOutOfStock.Text = _allProducts.Count(x => x.IsOutOfStock).ToString();
        }

        private void DgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _allProducts.Count) return;
            var p   = _allProducts[e.RowIndex];
            var row = dgvProducts.Rows[e.RowIndex];

            if (p.IsOutOfStock)
            {
                row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 100, 100);
            }
            else if (p.IsLowStock)
            {
                row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 180, 0);
            }
            else
            {
                row.DefaultCellStyle.ForeColor = Color.White;
                if (dgvProducts.Columns[e.ColumnIndex].Name == "colStatus" && e.CellStyle != null)
                    e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // CRUD HANDLERS
        // ─────────────────────────────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var categories = _service.GetAllCategories();
            if (categories.Count == 0)
            {
                MessageBox.Show("Please add at least one category first.", "No Categories", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var dlg = new ProductDialog(null, categories);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _service.AddProduct(dlg.Product);
                if (ok) { LoadProducts(); MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a product to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            int id = (int)dgvProducts.SelectedRows[0].Cells["colId"].Value;
            var product = _service.GetProduct(id);
            if (product == null) return;

            var categories = _service.GetAllCategories();
            using var dlg = new ProductDialog(product, categories);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _service.UpdateProduct(dlg.Product);
                if (ok) { LoadProducts(); MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a product to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            string name = dgvProducts.SelectedRows[0].Cells["colName"].Value.ToString()!;
            int    id   = (int)dgvProducts.SelectedRows[0].Cells["colId"].Value;

            if (MessageBox.Show($"Delete \"{name}\"?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            var (ok, msg) = _service.DeleteProduct(id);
            if (ok) { LoadProducts(); MessageBox.Show(msg, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            else MessageBox.Show(msg, "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnCategories_Click(object? sender, EventArgs e)
        {
            using var dlg = new CategoryDialog(_service);
            dlg.ShowDialog();
            LoadCategories();
            LoadProducts();
        }
    }
}
