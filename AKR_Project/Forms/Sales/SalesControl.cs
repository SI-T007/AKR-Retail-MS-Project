using AKR_Project.Models;
using AKR_Project.Services;
using AKR_Project.Helpers;

namespace AKR_Project.Forms.Sales
{
    public class SalesControl : UserControl
    {
        private readonly SaleService _service = new();
        private readonly List<SaleItem> _cartItems = new();
        private List<Product> _products = new();

        private DataGridView dgvProducts = null!;
        private DataGridView dgvCart = null!;
        private DataGridView dgvHistory = null!;

        private TextBox txtSearch = null!;
        private TextBox txtSearchHistory = null!;
        private NumericUpDown nudQty = null!;
        private NumericUpDown nudDiscount = null!;

        private Label lblInvoice = null!;
        private Label lblSubtotal = null!;
        private Label lblNetTotal = null!;
        private Label lblCartCount = null!;

        public SalesControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadProducts();
            RefreshInvoiceNumber();
            LoadHistory();
        }

        // ══════════════════════════════════════════════════════════════
        //  LAYOUT  —  3-column TableLayoutPanel, fully Dock-based
        // ══════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Padding     = new Padding(8)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32)); // Left: Products
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43)); // Center: Cart & Billing
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25)); // Right: History
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(BuildLeftPanel(),   0, 0);
            root.Controls.Add(BuildCenterPanel(), 1, 0);
            root.Controls.Add(BuildRightPanel(),  2, 0);

            this.Controls.Add(root);
        }

        // ── LEFT: Product List ────────────────────────────────────────
        private Panel BuildLeftPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 6, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(41, 128, 185) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // 1 search bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 2 products grid

            tbl.Controls.Add(new Label
            {
                Text      = "📦  Products",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            txtSearch = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Search products..."
            };
            txtSearch.TextChanged += (s, e) => LoadProducts();
            tbl.Controls.Add(txtSearch, 0, 1);

            dgvProducts = MakeGrid();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPId", HeaderText = "ID", Visible = false });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPName", HeaderText = "Product", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPStock", HeaderText = "Stock", Width = 65 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPPrice", HeaderText = "Price", Width = 90 });
            dgvProducts.CellDoubleClick += DgvProducts_DoubleClick;
            tbl.Controls.Add(dgvProducts, 0, 2);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ── CENTER: Cart & Billing ────────────────────────────────────
        private Panel BuildCenterPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(6, 0, 6, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(39, 174, 96) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 7,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 invoice title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));  // 1 qty + add/remove row
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));  // 2 cart count title
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 cart grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 160)); // 4 billing panel
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // 5 clear button
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // 6 complete sale button

            // Invoice Title panel
            var pnlInvTitle = new Panel { Dock = DockStyle.Fill };
            var lblTitle = new Label { Text = "🧾  Invoice #:", Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(140, 180, 255), AutoSize = true, Location = new Point(0, 8) };
            lblInvoice = new Label { Text = "---", Font = new Font("Segoe UI Black", 12f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(110, 5) };
            pnlInvTitle.Controls.AddRange(new Control[] { lblTitle, lblInvoice });
            tbl.Controls.Add(pnlInvTitle, 0, 0);

            // Qty Row
            var flowQty = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.Transparent };
            flowQty.Controls.Add(new Label { Text = "QTY:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(140, 180, 255), AutoSize = false, Size = new Size(38, 28), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 4, 4, 0) });
            
            nudQty = new NumericUpDown
            {
                Size = new Size(70, 28),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 9999,
                Value = 1,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 8, 0)
            };
            flowQty.Controls.Add(nudQty);

            var btnAdd = MakeBtn("➕ Add Selected", Color.FromArgb(41, 128, 185));
            btnAdd.Size = new Size(130, 32);
            btnAdd.Click += BtnAddToCart_Click;
            flowQty.Controls.Add(btnAdd);

            var btnRemove = MakeBtn("🗑️ Remove", Color.FromArgb(192, 57, 43));
            btnRemove.Size = new Size(100, 32);
            btnRemove.Click += (s, e) => RemoveFromCart();
            flowQty.Controls.Add(btnRemove);

            tbl.Controls.Add(flowQty, 0, 1);

            // Cart label
            lblCartCount = new Label
            {
                Text      = "🛒  Cart (0 items)",
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            tbl.Controls.Add(lblCartCount, 0, 2);

            // Cart Grid
            dgvCart = MakeGrid();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCPid", HeaderText = "ID", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCName", HeaderText = "Product", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCQty", HeaderText = "Qty", Width = 60 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCPrice", HeaderText = "Price", Width = 90 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCSubtotal", HeaderText = "Subtotal", Width = 105 });
            tbl.Controls.Add(dgvCart, 0, 3);

            // Billing panel using TableLayoutPanel
            var pnlBilling = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 25, 50), Padding = new Padding(6) };
            var tblBilling = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, BackColor = Color.Transparent };
            tblBilling.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblBilling.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblBilling.RowStyles.Add(new RowStyle(SizeType.Percent, 28)); // Subtotal
            tblBilling.RowStyles.Add(new RowStyle(SizeType.Percent, 28)); // Discount
            tblBilling.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));  // Divider
            tblBilling.RowStyles.Add(new RowStyle(SizeType.Percent, 44)); // Net Total

            tblBilling.Controls.Add(new Label { Text = "Subtotal:", Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(180, 200, 255), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            lblSubtotal = new Label { Text = "Rs. 0.00", Font = new Font("Segoe UI Black", 12f, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            tblBilling.Controls.Add(lblSubtotal, 1, 0);

            tblBilling.Controls.Add(new Label { Text = "Discount (Rs.):", Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(180, 200, 255), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            
            var pnlDiscInput = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 2, 0, 2) };
            nudDiscount = new NumericUpDown
            {
                Dock = DockStyle.Right,
                Width = 140,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                Minimum = 0,
                Maximum = 9999999,
                DecimalPlaces = 2,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudDiscount.ValueChanged += (s, e) => UpdateTotals();
            pnlDiscInput.Controls.Add(nudDiscount);
            tblBilling.Controls.Add(pnlDiscInput, 1, 1);

            // Divider Line
            tblBilling.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(41, 128, 185) }, 0, 2);
            tblBilling.SetColumnSpan(tblBilling.Controls[tblBilling.Controls.Count - 1], 2);

            tblBilling.Controls.Add(new Label { Text = "NET TOTAL:", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 200, 255), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
            lblNetTotal = new Label { Text = "Rs. 0.00", Font = new Font("Segoe UI Black", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(39, 174, 96), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            tblBilling.Controls.Add(lblNetTotal, 1, 3);

            pnlBilling.Controls.Add(tblBilling);
            tbl.Controls.Add(pnlBilling, 0, 4);

            // Action buttons
            var btnClear = MakeBtn("🗑️  Clear Cart", Color.FromArgb(52, 73, 94));
            btnClear.Dock = DockStyle.Fill;
            btnClear.Click += (s, e) => ClearCart();
            tbl.Controls.Add(btnClear, 0, 5);

            var btnCheckout = MakeBtn("✅  COMPLETE SALE", Color.FromArgb(39, 174, 96));
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.Font = new Font("Segoe UI Black", 12f, FontStyle.Bold);
            btnCheckout.Click += BtnCheckout_Click;
            tbl.Controls.Add(btnCheckout, 0, 6);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ── RIGHT: Sales History ──────────────────────────────────────
        private Panel BuildRightPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(6, 0, 0, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(142, 68, 173) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // 1 search bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 2 history grid

            tbl.Controls.Add(new Label
            {
                Text      = "📜  Sales History",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            txtSearchHistory = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = Color.FromArgb(35, 50, 90),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Search invoice..."
            };
            txtSearchHistory.TextChanged += (s, e) => LoadHistory();
            tbl.Controls.Add(txtSearchHistory, 0, 1);

            dgvHistory = MakeGrid();
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHInv", HeaderText = "Invoice", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHNet", HeaderText = "Net", Width = 90 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHSaleId", HeaderText = "ID", Visible = false });
            dgvHistory.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowInvoiceDetail(); };
            tbl.Controls.Add(dgvHistory, 0, 2);

            pnl.Controls.Add(tbl);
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

        private Button MakeBtn(string text, Color color)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = new Font("Segoe UI Semibold", 9.5f),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 6, 0),
                AutoSize  = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        // ══════════════════════════════════════════════════════════════
        //  DATA LOGIC & EVENTS
        // ══════════════════════════════════════════════════════════════
        private void LoadProducts()
        {
            _products = _service.GetAvailableProducts(txtSearch.Text.Trim());
            dgvProducts.Rows.Clear();
            foreach (var p in _products)
                dgvProducts.Rows.Add(p.ProductId, p.Name, p.StockQuantity, $"Rs. {p.SalePrice:N2}");
        }

        private void LoadHistory()
        {
            dgvHistory.Rows.Clear();
            var sales = _service.GetSalesHistory(search: txtSearchHistory?.Text.Trim() ?? "");
            foreach (var s in sales)
                dgvHistory.Rows.Add(s.InvoiceNumber, $"Rs. {s.NetTotal:N2}", s.SaleId);
        }

        private void RefreshInvoiceNumber() => lblInvoice.Text = _service.GetNextInvoiceNumber();

        private void DgvProducts_DoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            if (row.Cells["colPId"].Value != null)
            {
                int prodId = Convert.ToInt32(row.Cells["colPId"].Value);
                var product = _products.FirstOrDefault(p => p.ProductId == prodId);
                if (product != null) AddProductToCart(product, (int)nudQty.Value);
            }
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var row = dgvProducts.SelectedRows[0];
            if (row.Cells["colPId"].Value != null)
            {
                int prodId = Convert.ToInt32(row.Cells["colPId"].Value);
                var product = _products.FirstOrDefault(p => p.ProductId == prodId);
                if (product != null) AddProductToCart(product, (int)nudQty.Value);
            }
        }

        private void AddProductToCart(Product product, int qty)
        {
            var existing = _cartItems.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null)
            {
                if (existing.Quantity + qty > product.StockQuantity)
                {
                    MessageBox.Show($"Cannot add more of '{product.Name}'. Only {product.StockQuantity} available in stock.", "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity += qty;
            }
            else
            {
                if (qty > product.StockQuantity)
                {
                    MessageBox.Show($"Cannot add '{product.Name}'. Only {product.StockQuantity} available in stock.", "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _cartItems.Add(new SaleItem { ProductId = product.ProductId, ProductName = product.Name, Quantity = qty, Price = product.SalePrice });
            }
            RefreshCart();
        }

        private void RemoveFromCart()
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            var row = dgvCart.SelectedRows[0];
            if (row.Cells["colCPid"].Value != null)
            {
                int prodId = Convert.ToInt32(row.Cells["colCPid"].Value);
                var item = _cartItems.FirstOrDefault(i => i.ProductId == prodId);
                if (item != null)
                {
                    _cartItems.Remove(item);
                    RefreshCart();
                }
            }
        }

        private void ClearCart()
        {
            _cartItems.Clear();
            nudDiscount.Value = 0;
            RefreshCart();
            RefreshInvoiceNumber();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (var item in _cartItems)
                dgvCart.Rows.Add(item.ProductId, item.ProductName, item.Quantity, $"Rs. {item.Price:N2}", $"Rs. {item.Total:N2}");
            UpdateTotals();
            lblCartCount.Text = $"🛒  Cart ({_cartItems.Count} item{(_cartItems.Count == 1 ? "" : "s")})";
        }

        private void UpdateTotals()
        {
            decimal subtotal = _cartItems.Sum(i => i.Total);
            decimal discount = nudDiscount?.Value ?? 0;
            decimal net      = Math.Max(0, subtotal - discount);
            lblSubtotal.Text = $"Rs. {subtotal:N2}";
            lblNetTotal.Text  = $"Rs. {net:N2}";
            lblNetTotal.ForeColor = net > 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = _cartItems.Sum(i => i.Total);
            decimal discount = nudDiscount.Value;
            decimal net      = subtotal - discount;

            if (net < 0)
            {
                MessageBox.Show("Discount cannot exceed the subtotal.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Complete sale?\n\nItems: {_cartItems.Count}\nSubtotal: Rs. {subtotal:N2}\nDiscount: Rs. {discount:N2}\nNet Total: Rs. {net:N2}",
                "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (ok, invoiceOrMsg, saleId) = _service.AddSale(_cartItems, discount);
            if (ok)
            {
                MessageBox.Show($"✅ Sale Complete!\nInvoice: {invoiceOrMsg}\nNet Total: Rs. {net:N2}", "Sale Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                var sale = _service.GetSaleById(saleId);
                var items = _service.GetSaleItems(saleId);
                if (sale != null && items != null)
                {
                    var printConfirm = MessageBox.Show("Would you like to print the receipt invoice?", "Print Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (printConfirm == DialogResult.Yes)
                    {
                        PrintHelper.PrintReceipt(sale, items);
                    }
                }

                ClearCart();
                LoadProducts();
                LoadHistory();
            }
            else MessageBox.Show(invoiceOrMsg, "Sale Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowInvoiceDetail()
        {
            if (dgvHistory.SelectedRows.Count == 0) return;
            int saleId = (int)dgvHistory.SelectedRows[0].Cells["colHSaleId"].Value;
            var sale   = _service.GetSaleById(saleId);
            var items  = _service.GetSaleItems(saleId);
            if (sale == null) return;

            string details = $"Invoice: {sale.InvoiceNumber}\nDate: {sale.Date:dd MMM yyyy HH:mm}\n\nItems:\n";
            foreach (var item in items)
                details += $"  • {item.ProductName}  x{item.Quantity}  @ Rs.{item.Price:N2}  = Rs.{item.Total:N2}\n";
            details += $"\nSubtotal: Rs. {sale.TotalAmount:N2}\nDiscount: Rs. {sale.Discount:N2}\nNet Total: Rs. {sale.NetTotal:N2}";
            MessageBox.Show(details, $"Invoice {sale.InvoiceNumber}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
