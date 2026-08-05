using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.Purchase
{
    public class PurchaseControl : UserControl
    {
        private readonly PurchaseService _service = new();
        private readonly List<PurchaseItem> _cart = new();
        private List<Product> _products = new();

        // Entry controls
        private ComboBox      cmbProduct  = null!;
        private NumericUpDown nudQty      = null!;
        private NumericUpDown nudPrice    = null!;
        private Label         lblMargin   = null!;

        // Cart
        private DataGridView  dgvCart     = null!;
        private Label         lblTotal    = null!;
        private Label         lblCartBadge= null!;

        // History
        private DataGridView  dgvHistory  = null!;
        private DataGridView  dgvDetail   = null!;
        private DateTimePicker dtpFrom    = null!;
        private DateTimePicker dtpTo      = null!;

        public PurchaseControl()
        {
            this.Dock      = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadProducts();
            LoadHistory();
        }

        // ══════════════════════════════════════════════════════════════
        //  LAYOUT  —  2-column TableLayoutPanel, fully Dock-based
        // ══════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Padding     = new Padding(8)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45)); // left  – new purchase
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55)); // right – history
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(BuildLeftPanel(),  0, 0);
            root.Controls.Add(BuildRightPanel(), 1, 0);
            this.Controls.Add(root);
        }

        // ── LEFT: New Purchase Entry ──────────────────────────────────
        private Panel BuildLeftPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 6, 0)
            };

            // top accent
            pnl.Controls.Add(new Panel { Dock=DockStyle.Top, Height=5, BackColor=Color.FromArgb(41,128,185) });

            // inner TableLayout: title | product | qty+price | cart-label | cart-grid | total | buttons
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 8,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));   // 0 title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));   // 1 product combo
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));   // 2 qty + price
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));   // 3 margin hint
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));   // 4 cart label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent,  100));  // 5 cart grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // 6 total bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));   // 7 buttons

            tbl.Controls.Add(BuildLeftTitle(),      0, 0);
            tbl.Controls.Add(BuildProductRow(),     0, 1);
            tbl.Controls.Add(BuildQtyPriceRow(),    0, 2);
            tbl.Controls.Add(BuildMarginRow(),      0, 3);
            tbl.Controls.Add(BuildCartLabel(),      0, 4);
            tbl.Controls.Add(BuildCartGrid(),       0, 5);
            tbl.Controls.Add(BuildTotalBar(),       0, 6);
            tbl.Controls.Add(BuildActionButtons(),  0, 7);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Control BuildLeftTitle()
        {
            return new Label
            {
                Text      = "🛒  New Purchase Entry",
                Font      = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private Control BuildProductRow()
        {
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Combo

            tbl.Controls.Add(new Label { Text="SELECT PRODUCT", Font=new Font("Segoe UI",8f,FontStyle.Bold), ForeColor=Color.FromArgb(100,150,220), Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleLeft }, 0, 0);

            cmbProduct = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProduct.SelectedIndexChanged += CmbProduct_Changed;
            tbl.Controls.Add(cmbProduct, 0, 1);
            return tbl;
        }

        private Control BuildQtyPriceRow()
        {
            var pnl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 3,
                RowCount    = 2,
                BackColor   = Color.Transparent
            };
            pnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            pnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            pnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            pnl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            pnl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            pnl.Controls.Add(MiniLabel("QUANTITY"),            0, 0);
            pnl.Controls.Add(MiniLabel("PURCHASE PRICE (Rs.)"),1, 0);

            nudQty = new NumericUpDown { Dock=DockStyle.Fill, Font=new Font("Segoe UI",11f), BackColor=Color.FromArgb(35,50,90), ForeColor=Color.White, Minimum=1, Maximum=99999, Value=1, BorderStyle=BorderStyle.FixedSingle, Margin=new Padding(0,0,6,0) };

            nudPrice = new NumericUpDown { Dock=DockStyle.Fill, Font=new Font("Segoe UI",11f), BackColor=Color.FromArgb(35,50,90), ForeColor=Color.White, Minimum=0, Maximum=9999999, DecimalPlaces=2, BorderStyle=BorderStyle.FixedSingle, Margin=new Padding(0,0,6,0) };
            nudPrice.ValueChanged += (s,e) => UpdateMarginHint();

            var btnAdd = new Button { Text="➕ Add", Dock=DockStyle.Fill, Font=new Font("Segoe UI Semibold",10f), BackColor=Color.FromArgb(41,128,185), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAddToCart_Click;

            pnl.Controls.Add(nudQty,   0, 1);
            pnl.Controls.Add(nudPrice, 1, 1);
            pnl.Controls.Add(btnAdd,   2, 1);
            return pnl;
        }

        private Control BuildMarginRow()
        {
            lblMargin = new Label
            {
                Text      = "ℹ️  Select a product to see margin info",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            return lblMargin;
        }

        private Control BuildCartLabel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            lblCartBadge = new Label
            {
                Text      = "📋  Cart  (0 items)",
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnl.Controls.Add(lblCartBadge);
            return pnl;
        }

        private Control BuildCartGrid()
        {
            dgvCart = MakeGrid();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name="cPid",      HeaderText="ID",       FillWeight=6  });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name="cProduct",  HeaderText="Product",  FillWeight=40 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name="cQty",      HeaderText="Qty",      FillWeight=11 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name="cPrice",    HeaderText="Price",    FillWeight=22 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name="cSubtotal", HeaderText="Subtotal", FillWeight=21 });
            return dgvCart;
        }

        private Control BuildTotalBar()
        {
            var pnl = new Panel { Dock=DockStyle.Fill, BackColor=Color.FromArgb(18,25,50) };
            pnl.Controls.Add(new Label { Text="GRAND TOTAL:", Font=new Font("Segoe UI Semibold",11f), ForeColor=Color.FromArgb(140,180,255), AutoSize=true, Location=new Point(12,14) });
            lblTotal = new Label { Text="Rs. 0.00", Font=new Font("Segoe UI Black",16f,FontStyle.Bold), ForeColor=Color.FromArgb(39,174,96), AutoSize=true, Location=new Point(175,9) };
            pnl.Controls.Add(lblTotal);
            return pnl;
        }

        private Control BuildActionButtons()
        {
            var flow = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.LeftToRight, WrapContents=true, BackColor=Color.Transparent, Padding=new Padding(0,4,0,0) };
            var btnSave   = MakeBtn("💾  Save Purchase", Color.FromArgb(39,174,96));   btnSave.Click   += BtnSave_Click;
            var btnRemove = MakeBtn("🗑️  Remove Item",   Color.FromArgb(192,57,43));   btnRemove.Click += BtnRemove_Click;
            var btnClear  = MakeBtn("🔄  Clear Cart",    Color.FromArgb(52,73,94));    btnClear.Click  += (s,e) => ClearCart();
            flow.Controls.AddRange(new Control[]{ btnSave, btnRemove, btnClear });
            return flow;
        }

        // ── RIGHT: Purchase History ───────────────────────────────────
        private Panel BuildRightPanel()
        {
            var pnl = new Panel { Dock=DockStyle.Fill, BackColor=Color.FromArgb(22,30,58), Margin=new Padding(6,0,0,0) };
            pnl.Controls.Add(new Panel { Dock=DockStyle.Top, Height=5, BackColor=Color.FromArgb(142,68,173) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 4,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14,10,14,10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));   // 0 title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // 1 filter bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent,  55));   // 2 history grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent,  45));   // 3 detail grid

            tbl.Controls.Add(BuildRightTitle(),  0, 0);
            tbl.Controls.Add(BuildFilterBar(),   0, 1);
            tbl.Controls.Add(BuildHistoryGrid(), 0, 2);
            tbl.Controls.Add(BuildDetailSection(),0, 3);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Control BuildRightTitle()
        {
            return new Label
            {
                Text      = "📜  Purchase History",
                Font      = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private Control BuildFilterBar()
        {
            var flow = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.LeftToRight, WrapContents=true, BackColor=Color.Transparent };

            flow.Controls.Add(MiniLabelInline("FROM:"));
            dtpFrom = new DateTimePicker { Width=140, Format=DateTimePickerFormat.Short, Value=DateTime.Today.AddDays(-30), Font=new Font("Segoe UI",10f), Margin=new Padding(2,6,8,0) };
            flow.Controls.Add(dtpFrom);

            flow.Controls.Add(MiniLabelInline("TO:"));
            dtpTo = new DateTimePicker { Width=140, Format=DateTimePickerFormat.Short, Value=DateTime.Today, Font=new Font("Segoe UI",10f), Margin=new Padding(2,6,8,0) };
            flow.Controls.Add(dtpTo);

            var btnFilter = MakeBtnSmall("🔍 Filter",   Color.FromArgb(41,128,185));  btnFilter.Click += (s,e) => LoadHistory();
            var btnAll    = MakeBtnSmall("📋 All Time", Color.FromArgb(52,73,94));    btnAll.Click    += (s,e) => { dtpFrom.Value=DateTime.Today.AddYears(-5); dtpTo.Value=DateTime.Today; LoadHistory(); };

            flow.Controls.AddRange(new Control[]{ btnFilter, btnAll });
            return flow;
        }

        private Control BuildHistoryGrid()
        {
            var pnl = new Panel { Dock=DockStyle.Fill, Padding=new Padding(0,0,0,6) };
            pnl.Controls.Add(new Label { Text="Purchase Records", Font=new Font("Segoe UI Semibold",10f), ForeColor=Color.FromArgb(140,180,255), Dock=DockStyle.Top, Height=22 });

            dgvHistory = MakeGrid();
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name="hId",    HeaderText="#",      FillWeight=8  });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name="hDate",  HeaderText="Date",   FillWeight=40 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name="hTotal", HeaderText="Total",  FillWeight=30 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name="hItems", HeaderText="Items",  FillWeight=22 });
            dgvHistory.SelectionChanged += DgvHistory_SelectionChanged;

            pnl.Controls.Add(dgvHistory);
            return pnl;
        }

        private Control BuildDetailSection()
        {
            var pnl = new Panel { Dock=DockStyle.Fill, Padding=new Padding(0,6,0,0) };
            pnl.Controls.Add(new Label { Text="📦  Items in Selected Purchase", Font=new Font("Segoe UI Semibold",10f), ForeColor=Color.FromArgb(140,180,255), Dock=DockStyle.Top, Height=22 });

            dgvDetail = MakeGrid();
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name="dProduct",  HeaderText="Product",  FillWeight=46 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name="dQty",      HeaderText="Qty",      FillWeight=14 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name="dPrice",    HeaderText="Price",    FillWeight=20 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name="dSubtotal", HeaderText="Subtotal", FillWeight=20 });

            pnl.Controls.Add(dgvDetail);
            return pnl;
        }

        // ══════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════
        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                Dock                = DockStyle.Fill,
                BackgroundColor     = Color.FromArgb(18, 25, 50),
                GridColor           = Color.FromArgb(35, 50, 85),
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false,
                AllowUserToAddRows  = false,
                ReadOnly            = true,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect         = false,
                Font                = new Font("Segoe UI", 10f),
                RowTemplate         = { Height = 32 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.DefaultCellStyle.BackColor          = Color.FromArgb(22, 30, 58);
            dgv.DefaultCellStyle.ForeColor          = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor       = Color.FromArgb(26, 35, 65);
            dgv.ColumnHeadersDefaultCellStyle.BackColor         = Color.FromArgb(15, 22, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor         = Color.FromArgb(100, 160, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding           = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight      = 38;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private Label MiniLabel(string text)
            => new Label { Text=text, Font=new Font("Segoe UI",8f,FontStyle.Bold), ForeColor=Color.FromArgb(100,150,220), Dock=DockStyle.Fill, TextAlign=ContentAlignment.BottomLeft };

        private Label MiniLabelInline(string text)
            => new Label { Text=text, Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(100,150,220), AutoSize=false, Width=40, TextAlign=ContentAlignment.MiddleRight, Margin=new Padding(0,8,2,0) };

        private Button MakeBtn(string text, Color color)
        {
            var btn = new Button { Text=text, Font=new Font("Segoe UI Semibold",9.5f), BackColor=color, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Margin=new Padding(0,0,6,0), AutoSize=false, Size=new Size(155,36) };
            btn.FlatAppearance.BorderSize=0;
            btn.MouseEnter+=(s,e)=>btn.BackColor=ControlPaint.Light(color,.2f);
            btn.MouseLeave+=(s,e)=>btn.BackColor=color;
            return btn;
        }

        private Button MakeBtnSmall(string text, Color color)
        {
            var btn = new Button { Text=text, Font=new Font("Segoe UI",9.5f), BackColor=color, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Margin=new Padding(0,6,6,0), AutoSize=false, Size=new Size(110,34) };
            btn.FlatAppearance.BorderSize=0;
            btn.MouseEnter+=(s,e)=>btn.BackColor=ControlPaint.Light(color,.2f);
            btn.MouseLeave+=(s,e)=>btn.BackColor=color;
            return btn;
        }

        // ══════════════════════════════════════════════════════════════
        //  DATA  LOGIC
        // ══════════════════════════════════════════════════════════════
        private void LoadProducts()
        {
            _products = _service.GetAllProducts();
            cmbProduct.Items.Clear();
            foreach (var p in _products)
                cmbProduct.Items.Add($"{p.Name}  [{p.UnitType}]  Stock: {p.StockQuantity}");
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void CmbProduct_Changed(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex < 0 || cmbProduct.SelectedIndex >= _products.Count) return;
            var p = _products[cmbProduct.SelectedIndex];
            nudPrice.Value = p.PurchasePrice;
            UpdateMarginHint();
        }

        private void UpdateMarginHint()
        {
            if (cmbProduct.SelectedIndex < 0 || cmbProduct.SelectedIndex >= _products.Count) return;
            var p        = _products[cmbProduct.SelectedIndex];
            decimal margin = p.SalePrice - nudPrice.Value;
            decimal pct    = nudPrice.Value > 0 ? (margin / nudPrice.Value) * 100 : 0;
            lblMargin.Text      = $"ℹ️  Sell Price: Rs.{p.SalePrice:N2}   →   Margin: Rs.{margin:N2} ({pct:N1}%)";
            lblMargin.ForeColor = margin >= 0 ? Color.FromArgb(39,174,96) : Color.FromArgb(255,80,80);
        }

        private void LoadHistory()
        {
            dgvHistory.Rows.Clear();
            dgvDetail.Rows.Clear();
            foreach (var pur in _service.GetPurchaseHistory(dtpFrom.Value.Date, dtpTo.Value.Date))
            {
                var items = _service.GetPurchaseItems(pur.PurchaseId);
                dgvHistory.Rows.Add(pur.PurchaseId, pur.Date.ToString("dd MMM yyyy  HH:mm"), $"Rs. {pur.TotalAmount:N2}", $"{items.Count} item(s)");
            }
        }

        private void DgvHistory_SelectionChanged(object? sender, EventArgs e)
        {
            dgvDetail.Rows.Clear();
            if (dgvHistory.SelectedRows.Count == 0) return;
            int id = (int)dgvHistory.SelectedRows[0].Cells["hId"].Value;
            foreach (var item in _service.GetPurchaseItems(id))
                dgvDetail.Rows.Add(item.ProductName, item.Quantity, $"Rs. {item.Price:N2}", $"Rs. {item.Total:N2}");
        }

        // ── Cart Logic ─────────────────────────────────────────────────
        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex < 0 || cmbProduct.SelectedIndex >= _products.Count)
            { ShowWarn("Please select a product."); return; }

            var product  = _products[cmbProduct.SelectedIndex];
            int qty      = (int)nudQty.Value;
            decimal price= nudPrice.Value;

            if (price <= 0) { ShowWarn("Purchase price must be greater than zero."); return; }

            // Merge if same product already in cart
            var existing = _cart.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null) { existing.Quantity += qty; existing.Price = price; }
            else _cart.Add(new PurchaseItem { ProductId=product.ProductId, ProductName=product.Name, Quantity=qty, Price=price });

            RefreshCart();
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) { ShowWarn("Select a cart item to remove."); return; }
            var row = dgvCart.SelectedRows[0];
            if (row.Cells["cPid"].Value != null)
            {
                int prodId = Convert.ToInt32(row.Cells["cPid"].Value);
                var item = _cart.FirstOrDefault(i => i.ProductId == prodId);
                if (item != null)
                {
                    _cart.Remove(item);
                    RefreshCart();
                }
            }
        }

        private void ClearCart()
        {
            _cart.Clear();
            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (var item in _cart)
                dgvCart.Rows.Add(item.ProductId, item.ProductName, item.Quantity, $"Rs. {item.Price:N2}", $"Rs. {item.Total:N2}");

            decimal total    = _cart.Sum(i => i.Total);
            lblTotal.Text    = $"Rs. {total:N2}";
            lblTotal.ForeColor = total > 0 ? Color.FromArgb(39,174,96) : Color.White;
            lblCartBadge.Text  = $"📋  Cart  ({_cart.Count} item{(_cart.Count==1?"":"s")})";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) { ShowWarn("Cart is empty. Add products before saving."); return; }

            decimal total = _cart.Sum(i => i.Total);
            if (MessageBox.Show(
                    $"Save purchase?\n\n{_cart.Count} item(s) — Total: Rs. {total:N2}\n\nStock will be updated automatically.",
                    "Confirm Purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var (ok, msg, _) = _service.AddPurchase(_cart);
            if (ok)
            {
                MessageBox.Show(msg, "Purchase Saved ✅", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCart();
                LoadProducts(); // refresh stock counts in dropdown
                LoadHistory();
            }
            else MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ShowWarn(string msg)
            => MessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
