using AKR_Project.Models;
using AKR_Project.Forms;

namespace AKR_Project.Forms.Inventory
{
    /// <summary>
    /// Modal dialog for Add / Edit Product. Pass null product for Add mode.
    /// </summary>
    public class ProductDialog : Form
    {
        public Product Product { get; private set; } = new();

        private TextBox txtName = null!;
        private ComboBox cmbCategory = null!, cmbUnit = null!;
        private NumericUpDown nudStock = null!, nudMinStock = null!, nudPurchasePrice = null!, nudSalePrice = null!;
        private Label lblMargin = null!;
        private readonly bool _isEdit;

        public ProductDialog(Product? existing, List<Category> categories)
        {
            _isEdit = existing != null;
            if (existing != null) Product = existing;
            BuildUI(categories);
            if (_isEdit) PopulateFields();
        }

        private void BuildUI(List<Category> categories)
        {
            this.Text = _isEdit ? "✏️  Edit Product" : "➕  Add New Product";
            this.Size = new Size(520, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(22, 30, 58);
            this.Font = new Font("Segoe UI", 10f);

            int y = 20;

            // Header
            var lblHeader = new Label
            {
                Text = _isEdit ? "Edit Product Details" : "Add New Product",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(20, y)
            };
            y += 45;

            var sep = new Panel { Location = new Point(20, y), Size = new Size(460, 2), BackColor = Color.FromArgb(41, 128, 185) };
            y += 15;

            // Product Name
            AddLabel("Product Name *", 20, y);  y += 25;
            txtName = AddTextBox(20, y, 460); y += 45;

            // Category + Unit Type
            AddLabel("Category *", 20, y);
            AddLabel("Unit Type *", 260, y);
            y += 25;

            cmbCategory = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10.5f), BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var cat in categories)
                cmbCategory.Items.Add(new ComboItem(cat.CategoryName, cat.CategoryId));
            cmbCategory.SelectedIndex = 0;

            cmbUnit = new ComboBox
            {
                Location = new Point(260, y), Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10.5f), BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUnit.Items.AddRange(new object[] { "Piece", "Packet", "Box" });
            cmbUnit.SelectedIndex = 0;
            y += 50;

            // Stock + Min Stock
            AddLabel("Current Stock", 20, y);
            AddLabel("Min Stock Level", 260, y);
            y += 25;
            nudStock    = AddNumeric(20, y, 0, 999999);
            nudMinStock = AddNumeric(260, y, 0, 9999);
            y += 50;

            // Purchase Price + Sale Price
            AddLabel("Purchase Price (Rs.) *", 20, y);
            AddLabel("Sale Price (Rs.) *", 260, y);
            y += 25;
            nudPurchasePrice = AddNumeric(20, y, 0, 9999999, 2);
            nudSalePrice     = AddNumeric(260, y, 0, 9999999, 2);
            nudPurchasePrice.ValueChanged += (s, e) => UpdateMargin();
            nudSalePrice.ValueChanged     += (s, e) => UpdateMargin();
            y += 50;

            // Profit margin label
            lblMargin = new Label
            {
                Text = "Profit Margin: Rs. 0.00  (0.00%)",
                Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(39, 174, 96),
                AutoSize = true, Location = new Point(20, y)
            };
            y += 40;

            // Buttons
            var btnSave = new Button
            {
                Text = _isEdit ? "💾  Save Changes" : "➕  Add Product",
                Location = new Point(20, y), Size = new Size(220, 42),
                Font = new Font("Segoe UI Semibold", 11f),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "✖  Cancel",
                Location = new Point(260, y), Size = new Size(220, 42),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            {
                lblHeader, sep, cmbCategory, cmbUnit,
                nudStock, nudMinStock, nudPurchasePrice, nudSalePrice,
                lblMargin, btnSave, btnCancel, txtName
            });
        }

        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220), AutoSize = true, Location = new Point(x, y)
            });
        }

        private TextBox AddTextBox(int x, int y, int w)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y), Size = new Size(w, 30),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(tb);
            return tb;
        }

        private NumericUpDown AddNumeric(int x, int y, decimal min, decimal max, int decimals = 0)
        {
            var nud = new NumericUpDown
            {
                Location = new Point(x, y), Size = new Size(220, 30),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White,
                Minimum = min, Maximum = max, DecimalPlaces = decimals,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(nud);
            return nud;
        }

        private void UpdateMargin()
        {
            decimal margin = nudSalePrice.Value - nudPurchasePrice.Value;
            decimal pct = nudPurchasePrice.Value > 0 ? (margin / nudPurchasePrice.Value) * 100 : 0;
            lblMargin.Text = $"Profit Margin: Rs. {margin:N2}  ({pct:N1}%)";
            lblMargin.ForeColor = margin >= 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
        }

        private void PopulateFields()
        {
            txtName.Text = Product.Name;
            nudStock.Value        = Product.StockQuantity;
            nudMinStock.Value     = Product.MinStockLevel;
            nudPurchasePrice.Value = Product.PurchasePrice;
            nudSalePrice.Value     = Product.SalePrice;
            cmbUnit.SelectedItem   = Product.UnitType;

            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (cmbCategory.Items[i] is ComboItem ci && ci.Id == Product.CategoryId)
                { cmbCategory.SelectedIndex = i; break; }
            }
            UpdateMargin();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (cmbCategory.SelectedItem is not ComboItem selectedCat)
            { MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            Product.Name          = txtName.Text.Trim();
            Product.CategoryId    = selectedCat.Id;
            Product.UnitType      = cmbUnit.SelectedItem?.ToString() ?? "Piece";
            Product.StockQuantity = (int)nudStock.Value;
            Product.MinStockLevel = (int)nudMinStock.Value;
            Product.PurchasePrice = nudPurchasePrice.Value;
            Product.SalePrice     = nudSalePrice.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
