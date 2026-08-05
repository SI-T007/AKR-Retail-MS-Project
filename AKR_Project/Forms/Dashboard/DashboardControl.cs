using AKR_Project.Database;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Forms.Dashboard
{
    public class DashboardControl : UserControl
    {
        private System.Windows.Forms.Timer _refreshTimer = null!;

        // KPI value labels
        private Label lblTotalProducts = null!, lblLowStock = null!, lblOutOfStock = null!;
        private Label lblDailySales = null!, lblWeeklySales = null!, lblMonthlySales = null!;
        private Label lblProfit = null!, lblEasyLoad = null!;
        private Label lblBankBalance = null!, lblESahulat = null!;

        // Grids
        private DataGridView dgvRecent = null!, dgvLowStock = null!;

        public DashboardControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadData();
            StartAutoRefresh();
        }

        // ─────────────────────────────────────────────────────────────────
        // LAYOUT — fully Dock / TableLayoutPanel based, zero overlap
        // ─────────────────────────────────────────────────────────────────
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 5, 10, 10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Auto-wrap KPI cards flow row
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Grids fill remaining height

            root.Controls.Add(BuildKpiContainer(), 0, 0);
            root.Controls.Add(BuildGridsRow(), 0, 1);

            this.Controls.Add(root);
        }

        private FlowLayoutPanel BuildKpiContainer()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 4),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            // High-compatibility BMP icons to prevent surrogate pair rendering bugs (like trailing parenthetical glyphs)
            flow.Controls.Add(MakeKpiCard("Total Products", "❖", Color.FromArgb(41, 128, 185),  out lblTotalProducts));
            flow.Controls.Add(MakeKpiCard("Low Stock",      "⚠",  Color.FromArgb(230, 126, 34), out lblLowStock));
            flow.Controls.Add(MakeKpiCard("Out of Stock",   "✖",  Color.FromArgb(192, 57, 43),  out lblOutOfStock));
            flow.Controls.Add(MakeKpiCard("Daily Sales",    "$",  Color.FromArgb(39, 174, 96),  out lblDailySales));
            flow.Controls.Add(MakeKpiCard("Weekly Sales",   "⏰",  Color.FromArgb(142, 68, 173), out lblWeeklySales));
            flow.Controls.Add(MakeKpiCard("Monthly Sales",  "⏳",  Color.FromArgb(22, 160, 133), out lblMonthlySales));
            flow.Controls.Add(MakeKpiCard("Profit / Loss",  "▲",  Color.FromArgb(39, 174, 96),  out lblProfit));
            flow.Controls.Add(MakeKpiCard("EasyLoad Bal.",  "☎",  Color.FromArgb(41, 128, 185), out lblEasyLoad));
            flow.Controls.Add(MakeKpiCard("Bank Cash Bal.", "🏦", Color.FromArgb(22, 160, 133), out lblBankBalance));
            flow.Controls.Add(MakeKpiCard("E-Sahulat Bal.", "🪪", Color.FromArgb(155, 89, 182), out lblESahulat));

            return flow;
        }

        private TableLayoutPanel BuildGridsRow()
        {
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68)); // recent sales — wider
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32)); // low stock — narrower
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(BuildGridPanel("📋  Recent Sales (last 20)", BuildRecentGrid()), 0, 0);
            tbl.Controls.Add(BuildGridPanel("⚠  Low Stock Items",         BuildLowStockGrid()), 1, 0);
            return tbl;
        }

        private Panel BuildGridPanel(string title, DataGridView dgv)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 0, 6, 0) };
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 0, 0, 4)
            };
            pnl.Controls.Add(dgv);
            pnl.Controls.Add(lbl);
            return pnl;
        }

        private DataGridView BuildRecentGrid()
        {
            dgvRecent = MakeGrid();
            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Invoice #",    FillWeight = 22 });
            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date",         FillWeight = 26 });
            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total (Rs.)",  FillWeight = 18 });
            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Discount",     FillWeight = 16 });
            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Net Total",    FillWeight = 18 });
            return dgvRecent;
        }

        private DataGridView BuildLowStockGrid()
        {
            dgvLowStock = MakeGrid();
            dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Product",   FillWeight = 55 });
            dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock",     FillWeight = 22 });
            dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Min Level", FillWeight = 23 });
            return dgvLowStock;
        }

        // ─────────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────────
        private Panel MakeKpiCard(string title, string icon, Color accent, out Label valueLabel)
        {
            var card = new Panel
            {
                Size = new Size(232, 84),
                BackColor = Color.FromArgb(22, 30, 58),
                Margin = new Padding(0, 0, 10, 10)
            };

            // Left side visual accent color bar
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            card.Controls.Add(bar);

            // TableLayoutPanel to structure icon vs values cleanly
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 6, 8, 6)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42)); // Icon space
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // Value + Label space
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
            rightTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 55)); // Value text top half
            rightTbl.RowStyles.Add(new RowStyle(SizeType.Percent, 45)); // Title text bottom half

            valueLabel = new Label
            {
                Text = "—",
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

        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(22, 30, 58),
                GridColor       = Color.FromArgb(40, 55, 90),
                BorderStyle     = BorderStyle.None,
                RowHeadersVisible  = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9.5f),
                RowTemplate = { Height = 30 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.DefaultCellStyle.BackColor          = Color.FromArgb(22, 30, 58);
            dgv.DefaultCellStyle.ForeColor          = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 65);
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = Color.FromArgb(15, 22, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Color.FromArgb(140, 180, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI Semibold", 9.5f);
            dgv.ColumnHeadersHeight      = 38;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        // ─────────────────────────────────────────────────────────────────
        // DATA
        // ─────────────────────────────────────────────────────────────────
        public void LoadData()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                lblTotalProducts.Text = GetScalar(conn, "SELECT COUNT(*) FROM PRODUCTS").ToString();
                lblLowStock.Text      = GetScalar(conn, "SELECT COUNT(*) FROM PRODUCTS WHERE StockQuantity > 0 AND StockQuantity <= MinStockLevel").ToString();
                lblOutOfStock.Text    = GetScalar(conn, "SELECT COUNT(*) FROM PRODUCTS WHERE StockQuantity <= 0").ToString();

                lblDailySales.Text   = "Rs. " + GetDecimal(conn, "SELECT ISNULL(SUM(NetTotal),0) FROM SALES WHERE CAST(Date AS DATE)=CAST(GETDATE() AS DATE)").ToString("N0");
                lblWeeklySales.Text  = "Rs. " + GetDecimal(conn, "SELECT ISNULL(SUM(NetTotal),0) FROM SALES WHERE Date>=DATEADD(DAY,-7,GETDATE())").ToString("N0");
                lblMonthlySales.Text = "Rs. " + GetDecimal(conn, "SELECT ISNULL(SUM(NetTotal),0) FROM SALES WHERE MONTH(Date)=MONTH(GETDATE()) AND YEAR(Date)=YEAR(GETDATE())").ToString("N0");

                decimal profit = GetDecimal(conn,
                    @"SELECT ISNULL(SUM((si.Price-p.PurchasePrice)*si.Quantity),0)
                      FROM SALE_ITEMS si
                      JOIN PRODUCTS p ON p.ProductId=si.ProductId
                      JOIN SALES s    ON s.SaleId=si.SaleId
                      WHERE MONTH(s.Date)=MONTH(GETDATE()) AND YEAR(s.Date)=YEAR(GETDATE())");
                lblProfit.Text      = "Rs. " + profit.ToString("N0");
                lblProfit.ForeColor = profit >= 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);

                lblEasyLoad.Text = "Rs. " + GetDecimal(conn, "SELECT ISNULL(SUM(Balance),0) FROM EASYLOAD_NETWORKS").ToString("N0");
                lblBankBalance.Text = "Rs. " + GetDecimal(conn, "SELECT ISNULL(SUM(Balance),0) FROM BANK_ACCOUNTS").ToString("N0");
                decimal deposits = GetDecimal(conn, "SELECT ISNULL(SUM(Amount),0) FROM ESAHULAT_DEPOSITS");
                decimal govtFees = GetDecimal(conn, "SELECT ISNULL(SUM(GovtFee),0) FROM ESAHULAT_ENTRIES");
                lblESahulat.Text = "Rs. " + (deposits - govtFees).ToString("N0");

                // Recent sales
                dgvRecent.Rows.Clear();
                using (var cmd = new SqlCommand("SELECT TOP 20 InvoiceNumber,CONVERT(VARCHAR,Date,120),TotalAmount,Discount,NetTotal FROM SALES ORDER BY Date DESC", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        dgvRecent.Rows.Add(r[0], r[1], $"Rs.{r[2]:N0}", $"Rs.{r[3]:N0}", $"Rs.{r[4]:N0}");

                // Low stock
                dgvLowStock.Rows.Clear();
                using (var cmd2 = new SqlCommand("SELECT Name,StockQuantity,MinStockLevel FROM PRODUCTS WHERE StockQuantity<=MinStockLevel ORDER BY StockQuantity", conn))
                using (var r2 = cmd2.ExecuteReader())
                    while (r2.Read())
                        dgvLowStock.Rows.Add(r2[0], r2[1], r2[2]);
            }
            catch { /* DB not ready yet */ }
        }

        private int     GetScalar (SqlConnection c, string sql) { using var cmd = new SqlCommand(sql, c); return Convert.ToInt32(cmd.ExecuteScalar()  ?? 0); }
        private decimal GetDecimal(SqlConnection c, string sql) { using var cmd = new SqlCommand(sql, c); return Convert.ToDecimal(cmd.ExecuteScalar() ?? 0); }

        private void StartAutoRefresh()
        {
            _refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _refreshTimer.Tick += (s, e) => LoadData();
            _refreshTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _refreshTimer?.Stop();
            base.Dispose(disposing);
        }
    }
}
