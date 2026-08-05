using AKR_Project.Database;
using AKR_Project.Models;
using AKR_Project.Services;
using AKR_Project.Helpers;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;

namespace AKR_Project.Forms.Reports
{
    public class ReportsControl : UserControl
    {
        private DataGridView dgvReport = null!;
        private ComboBox cmbReportType = null!;
        private DateTimePicker dtpFrom = null!, dtpTo = null!;
        private Label lblSummary = null!;

        public ReportsControl()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 4,
                BackColor   = Color.Transparent,
                Padding     = new Padding(8)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 Title
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 1 Controls Flow Row
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));  // 2 Summary Text Row
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 Grid Row

            // Title
            root.Controls.Add(new Label
            {
                Text      = "📊  Reports & Analytics",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Controls Flow Panel
            var pnlControls = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = Color.FromArgb(22, 30, 58),
                Padding       = new Padding(12, 10, 12, 10),
                Margin        = new Padding(0, 0, 0, 6)
            };

            pnlControls.Controls.Add(new Label { Text = "REPORT TYPE:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), AutoSize = false, Size = new Size(95, 28), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 4, 4, 0) });
            cmbReportType = new ComboBox { Width = 180, Font = new Font("Segoe UI", 10.5f), BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 12, 0) };
            cmbReportType.Items.AddRange(new object[] { "Sales Report", "Inventory Report", "Purchase Report", "Profit/Loss Report", "EasyLoad Report", "Bank / Cash Report", "Print Shop Report", "Nadra E-Sahulat Report" });
            cmbReportType.SelectedIndex = 0;
            pnlControls.Controls.Add(cmbReportType);

            pnlControls.Controls.Add(new Label { Text = "FROM:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), AutoSize = false, Size = new Size(50, 28), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 4, 4, 0) });
            dtpFrom = new DateTimePicker { Width = 130, Font = new Font("Segoe UI", 10f), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30), Margin = new Padding(0, 2, 12, 0) };
            pnlControls.Controls.Add(dtpFrom);

            pnlControls.Controls.Add(new Label { Text = "TO:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), AutoSize = false, Size = new Size(30, 28), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 4, 4, 0) });
            dtpTo = new DateTimePicker { Width = 130, Font = new Font("Segoe UI", 10f), Format = DateTimePickerFormat.Short, Value = DateTime.Today, Margin = new Padding(0, 2, 16, 0) };
            pnlControls.Controls.Add(dtpTo);

            var btnGenerate = MakeBtn("📊  Generate", Color.FromArgb(41, 128, 185));
            btnGenerate.Size = new Size(120, 32);
            btnGenerate.Click += BtnGenerate_Click;
            pnlControls.Controls.Add(btnGenerate);

            var btnExcelExport = MakeBtn("📗  Export Excel", Color.FromArgb(39, 174, 96));
            btnExcelExport.Size = new Size(130, 32);
            btnExcelExport.Click += BtnExportExcel_Click;
            pnlControls.Controls.Add(btnExcelExport);

            var btnPrint = MakeBtn("🖨️  Print", Color.FromArgb(52, 73, 94));
            btnPrint.Size = new Size(100, 32);
            btnPrint.Click += BtnPrint_Click;
            pnlControls.Controls.Add(btnPrint);

            root.Controls.Add(pnlControls, 0, 1);

            // Summary Text
            lblSummary = new Label
            {
                Text      = "Select a report type and click Generate.",
                Font      = new Font("Segoe UI Semibold", 10.5f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(lblSummary, 0, 2);

            // Report Grid
            dgvReport = MakeGrid();
            root.Controls.Add(dgvReport, 0, 3);

            this.Controls.Add(root);
        }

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

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            dgvReport.Columns.Clear();
            dgvReport.Rows.Clear();

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                switch (cmbReportType.SelectedIndex)
                {
                    case 0: GenerateSalesReport(conn); break;
                    case 1: GenerateInventoryReport(conn); break;
                    case 2: GeneratePurchaseReport(conn); break;
                    case 3: GenerateProfitReport(conn); break;
                    case 4: GenerateEasyLoadReport(conn); break;
                    case 5: GenerateBankReport(conn); break;
                    case 6: GeneratePrintShopReport(conn); break;
                    case 7: GenerateESahulatReport(conn); break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Report error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateSalesReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Invoice", "Invoice #");
            dgvReport.Columns.Add("Date", "Date");
            dgvReport.Columns.Add("Total", "Total (Rs.)");
            dgvReport.Columns.Add("Discount", "Discount (Rs.)");
            dgvReport.Columns.Add("Net", "Net Total (Rs.)");

            string sql = @"SELECT InvoiceNumber, CONVERT(VARCHAR,Date,120), TotalAmount, Discount, NetTotal
                           FROM SALES WHERE Date BETWEEN @from AND @to ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            decimal totalNet = 0;
            int count = 0;
            while (rdr.Read())
            {
                dgvReport.Rows.Add(rdr[0], rdr[1], $"Rs. {rdr[2]:N2}", $"Rs. {rdr[3]:N2}", $"Rs. {rdr[4]:N2}");
                totalNet += Convert.ToDecimal(rdr[4]); count++;
            }
            lblSummary.Text = $"Sales Report  |  {count} invoices  |  Total Net Revenue: Rs. {totalNet:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void GenerateInventoryReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Name",     "Product Name");
            dgvReport.Columns.Add("Category", "Category");
            dgvReport.Columns.Add("Stock",    "Stock Qty");
            dgvReport.Columns.Add("Unit",     "Unit");
            dgvReport.Columns.Add("PurchaseP","Purchase Price");
            dgvReport.Columns.Add("SaleP",    "Sale Price");
            dgvReport.Columns.Add("StockVal", "Stock Value (Rs.)");
            dgvReport.Columns.Add("Status",   "Status");

            string sql = @"SELECT p.Name, c.CategoryName, p.StockQuantity, p.UnitType,
                                  p.PurchasePrice, p.SalePrice,
                                  (p.StockQuantity * p.PurchasePrice) AS StockValue,
                                  CASE WHEN p.StockQuantity<=0 THEN 'Out of Stock'
                                       WHEN p.StockQuantity<=p.MinStockLevel THEN 'Low Stock'
                                       ELSE 'In Stock' END AS Status
                           FROM PRODUCTS p JOIN CATEGORIES c ON c.CategoryId=p.CategoryId
                           ORDER BY c.CategoryName, p.Name";
            using var cmd = new SqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            decimal totalValue = 0; int count = 0;
            while (rdr.Read())
            {
                dgvReport.Rows.Add(rdr[0], rdr[1], rdr[2], rdr[3],
                    $"Rs. {rdr[4]:N2}", $"Rs. {rdr[5]:N2}", $"Rs. {rdr[6]:N2}", rdr[7]);
                totalValue += Convert.ToDecimal(rdr[6]); count++;
            }
            lblSummary.Text = $"Inventory Report  |  {count} products  |  Total Stock Value: Rs. {totalValue:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void GeneratePurchaseReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("PurchaseId", "Purchase ID");
            dgvReport.Columns.Add("Date",       "Date");
            dgvReport.Columns.Add("Total",      "Total Amount (Rs.)");

            string sql = "SELECT PurchaseId, CONVERT(VARCHAR,Date,120), TotalAmount FROM PURCHASES WHERE Date BETWEEN @from AND @to ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            decimal total = 0; int count = 0;
            while (rdr.Read()) { dgvReport.Rows.Add(rdr[0], rdr[1], $"Rs. {rdr[2]:N2}"); total+=Convert.ToDecimal(rdr[2]); count++; }
            lblSummary.Text = $"Purchase Report  |  {count} purchases  |  Total Spent: Rs. {total:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void GenerateProfitReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Invoice",  "Invoice #");
            dgvReport.Columns.Add("Date",     "Date");
            dgvReport.Columns.Add("Revenue",  "Revenue (Rs.)");
            dgvReport.Columns.Add("CostPaid", "Cost (Rs.)");
            dgvReport.Columns.Add("Profit",   "Profit (Rs.)");

            string sql = @"SELECT s.InvoiceNumber, CONVERT(VARCHAR,s.Date,120),
                                  s.NetTotal,
                                  SUM(si.Quantity * p.PurchasePrice) AS Cost,
                                  s.NetTotal - SUM(si.Quantity * p.PurchasePrice) AS Profit
                           FROM SALES s
                           JOIN SALE_ITEMS si ON si.SaleId=s.SaleId
                           JOIN PRODUCTS p ON p.ProductId=si.ProductId
                           WHERE s.Date BETWEEN @from AND @to
                           GROUP BY s.SaleId, s.InvoiceNumber, s.Date, s.NetTotal
                           ORDER BY s.Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            decimal totalProfit = 0; int count = 0;
            while (rdr.Read())
            {
                decimal profit = Convert.ToDecimal(rdr[4]);
                dgvReport.Rows.Add(rdr[0], rdr[1], $"Rs. {rdr[2]:N2}", $"Rs. {rdr[3]:N2}", $"Rs. {profit:N2}");
                totalProfit += profit; count++;
            }
            lblSummary.Text = $"Profit/Loss Report  |  {count} sales  |  Net Profit: Rs. {totalProfit:N2}";
            lblSummary.ForeColor = totalProfit >= 0 ? Color.FromArgb(39,174,96) : Color.FromArgb(192,57,43);
        }

        private void GenerateEasyLoadReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Network", "Network");
            dgvReport.Columns.Add("Type",    "Type");
            dgvReport.Columns.Add("Amount",  "Amount (Rs.)");
            dgvReport.Columns.Add("Date",    "Date");

            string sql = @"SELECT n.NetworkName, t.Type, t.Amount, CONVERT(VARCHAR,t.Date,120)
                           FROM EASYLOAD_TRANSACTIONS t
                           JOIN EASYLOAD_NETWORKS n ON n.NetworkId=t.NetworkId
                           WHERE t.Date BETWEEN @from AND @to ORDER BY t.Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            int count=0; decimal totalSales=0, totalAdded=0;
            while (rdr.Read())
            {
                string type = rdr[1].ToString()!;
                decimal amt = Convert.ToDecimal(rdr[2]);
                dgvReport.Rows.Add(rdr[0], type, $"Rs. {amt:N2}", rdr[3]);
                if (type=="Sale") totalSales+=amt; else totalAdded+=amt;
                count++;
            }
            lblSummary.Text = $"EasyLoad Report  |  {count} transactions  |  Added: Rs. {totalAdded:N2}  |  Sold: Rs. {totalSales:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void BtnExportExcel_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0) { MessageBox.Show("Generate a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using var sfd = new SaveFileDialog { Filter="Excel Files|*.xlsx", FileName=$"AKR_Report_{DateTime.Now:yyyyMMdd_HHmm}.xlsx", Title="Export Report to Excel" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Report");

                // Headers
                for (int c = 0; c < dgvReport.Columns.Count; c++)
                    ws.Cells[1, c+1].Value = dgvReport.Columns[c].HeaderText;

                // Data
                for (int r = 0; r < dgvReport.Rows.Count; r++)
                    for (int c = 0; c < dgvReport.Columns.Count; c++)
                        ws.Cells[r+2, c+1].Value = dgvReport.Rows[r].Cells[c].Value?.ToString();

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                package.SaveAs(new System.IO.FileInfo(sfd.FileName));
                MessageBox.Show($"Report exported:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0) { MessageBox.Show("Generate a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            PrintHelper.PrintReport(cmbReportType.SelectedItem?.ToString() ?? "Report", dgvReport, lblSummary.Text);
        }

        private void GenerateBankReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("BankName", "Bank Name");
            dgvReport.Columns.Add("Type", "Type");
            dgvReport.Columns.Add("Amount", "Amount (Rs.)");
            dgvReport.Columns.Add("Description", "Description");
            dgvReport.Columns.Add("Date", "Date");

            string sql = @"SELECT b.BankName, t.Type, t.Amount, t.Description, CONVERT(VARCHAR,t.Date,120)
                           FROM BANK_TRANSACTIONS t
                           JOIN BANK_ACCOUNTS b ON b.BankId = t.BankId
                           WHERE t.Date BETWEEN @from AND @to
                           ORDER BY t.Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            int count = 0;
            decimal totalCashIn = 0;
            decimal totalCashOut = 0;
            while (rdr.Read())
            {
                string type = rdr[1].ToString()!;
                decimal amt = Convert.ToDecimal(rdr[2]);
                dgvReport.Rows.Add(rdr[0], type, $"Rs. {amt:N2}", rdr[3], rdr[4]);
                if (type == "CashIn") totalCashIn += amt; else totalCashOut += amt;
                count++;
            }
            lblSummary.Text = $"Bank Report  |  {count} transactions  |  Total Cash In: Rs. {totalCashIn:N2}  |  Total Cash Out: Rs. {totalCashOut:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void GeneratePrintShopReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Type", "Type");
            dgvReport.Columns.Add("Date", "Date");
            dgvReport.Columns.Add("ItemName", "Item / Service");
            dgvReport.Columns.Add("Quantity", "Qty");
            dgvReport.Columns.Add("Price", "Price");
            dgvReport.Columns.Add("Total", "Total (Rs.)");

            string sql = @"SELECT Type, CONVERT(VARCHAR,Date,120), ItemName, Quantity, Price, Total FROM (
                               SELECT 'Sale' AS Type, s.Date, i.ItemName, si.Quantity, si.Price, (si.Quantity * si.Price) AS Total
                               FROM PRINT_SALE_ITEMS si
                               JOIN PRINT_SALES s ON s.SaleId = si.SaleId
                               JOIN PRINT_ITEMS i ON i.ItemId = si.ItemId
                               WHERE s.Date BETWEEN @from AND @to
                               UNION ALL
                               SELECT 'Purchase' AS Type, p.Date, i.ItemName, pi.Quantity, pi.Price, (pi.Quantity * pi.Price) AS Total
                               FROM PRINT_PURCHASE_ITEMS pi
                               JOIN PRINT_PURCHASES p ON p.PurchaseId = pi.PurchaseId
                               JOIN PRINT_ITEMS i ON i.ItemId = pi.ItemId
                               WHERE p.Date BETWEEN @from AND @to
                           ) t ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            int count = 0;
            decimal totalSales = 0;
            decimal totalPurchases = 0;
            while (rdr.Read())
            {
                string type = rdr[0].ToString()!;
                int qty = Convert.ToInt32(rdr[3]);
                decimal price = Convert.ToDecimal(rdr[4]);
                decimal total = Convert.ToDecimal(rdr[5]);
                dgvReport.Rows.Add(type, rdr[1], rdr[2], qty, $"Rs. {price:N2}", $"Rs. {total:N2}");
                if (type == "Sale") totalSales += total; else totalPurchases += total;
                count++;
            }
            lblSummary.Text = $"Print Shop Report  |  {count} transactions  |  Total Sales: Rs. {totalSales:N2}  |  Total Purchases: Rs. {totalPurchases:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }

        private void GenerateESahulatReport(SqlConnection conn)
        {
            dgvReport.Columns.Add("Type", "Type");
            dgvReport.Columns.Add("Date", "Date");
            dgvReport.Columns.Add("Detail1", "Customer / Details");
            dgvReport.Columns.Add("Detail2", "Service Type / Desc");
            dgvReport.Columns.Add("Fee", "Fee Charged (Rs.)");
            dgvReport.Columns.Add("GovtFee", "Wallet Ded. (Rs.)");

            string sql = @"SELECT Type, CONVERT(VARCHAR,Date,120), Detail1, Detail2, Amt1, Amt2 FROM (
                               SELECT 'Customer Entry' AS Type, Date, CustomerName AS Detail1, ServiceType AS Detail2, Fee AS Amt1, GovtFee AS Amt2 
                               FROM ESAHULAT_ENTRIES 
                               WHERE Date BETWEEN @from AND @to
                               UNION ALL
                               SELECT 'Deposit' AS Type, Date, Description AS Detail1, 'Wallet Deposit' AS Detail2, 0 AS Amt1, Amount AS Amt2 
                               FROM ESAHULAT_DEPOSITS 
                               WHERE Date BETWEEN @from AND @to
                           ) t ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
            cmd.Parameters.AddWithValue("@to",   dtpTo.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            int count = 0;
            decimal totalFees = 0;
            decimal totalDeposits = 0;
            decimal totalGovtFees = 0;
            while (rdr.Read())
            {
                string type = rdr[0].ToString()!;
                decimal fee = Convert.ToDecimal(rdr[4]);
                decimal govtFee = Convert.ToDecimal(rdr[5]);
                dgvReport.Rows.Add(type, rdr[1], rdr[2], rdr[3], $"Rs. {fee:N2}", $"Rs. {govtFee:N2}");
                if (type == "Customer Entry")
                {
                    totalFees += fee;
                    totalGovtFees += govtFee;
                }
                else
                {
                    totalDeposits += govtFee; // In UNION, Amt2 for Deposit is the deposit Amount
                }
                count++;
            }
            lblSummary.Text = $"E-Sahulat Report  |  {count} items  |  Deposits: Rs. {totalDeposits:N2}  |  Fees Charged: Rs. {totalFees:N2}  |  Wallet Deductions: Rs. {totalGovtFees:N2}";
            lblSummary.ForeColor = Color.FromArgb(140, 180, 255);
        }
    }
}
