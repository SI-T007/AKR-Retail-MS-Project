using AKR_Project.Database;
using AKR_Project.Services;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Forms.Notifications
{
    public class NotificationsControl : UserControl
    {
        private DataGridView dgvNotifications = null!;
        private Label lblUnread = null!;

        public NotificationsControl()
        {
            InitializeUI();
            CheckAndGenerateAlerts();
            LoadNotifications();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(8)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 Title
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 1 Stats/Buttons Flow Row
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 2 Grid Row

            // Title
            root.Controls.Add(new Label
            {
                Text      = "🔔  Notifications & Alerts",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Stats / Buttons Row
            var pnlStats = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = Color.FromArgb(22, 30, 58),
                Padding       = new Padding(12, 10, 12, 10),
                Margin        = new Padding(0, 0, 0, 6)
            };

            pnlStats.Controls.Add(new Label { Text = "Unread Alerts:", Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(140, 180, 255), AutoSize = false, Size = new Size(110, 28), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 4, 2, 0) });
            lblUnread = new Label { Text = "0", Font = new Font("Segoe UI Black", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(255, 100, 100), AutoSize = false, Size = new Size(45, 28), TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 2, 12, 0) };
            pnlStats.Controls.Add(lblUnread);

            var btnMarkAll = MakeBtn("✅  Mark All Read", Color.FromArgb(39, 174, 96));
            btnMarkAll.Size = new Size(160, 32);
            btnMarkAll.Click += BtnMarkAllRead_Click;
            pnlStats.Controls.Add(btnMarkAll);

            var btnRefresh = MakeBtn("🔄  Refresh", Color.FromArgb(41, 128, 185));
            btnRefresh.Size = new Size(110, 32);
            btnRefresh.Click += (s, e) => { CheckAndGenerateAlerts(); LoadNotifications(); };
            pnlStats.Controls.Add(btnRefresh);

            var btnClear = MakeBtn("🗑️  Clear All Read", Color.FromArgb(52, 73, 94));
            btnClear.Size = new Size(160, 32);
            btnClear.Click += BtnClearRead_Click;
            pnlStats.Controls.Add(btnClear);

            root.Controls.Add(pnlStats, 0, 1);

            // Grid
            dgvNotifications = MakeGrid();
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNIcon", HeaderText = "", Width = 45 });
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNType", HeaderText = "Type", Width = 140 });
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNMsg",  HeaderText = "Message", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNDate", HeaderText = "Date", Width = 170 });
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNRead", HeaderText = "Status", Width = 100 });
            dgvNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNId",   HeaderText = "ID", Visible = false });
            dgvNotifications.CellFormatting += DgvN_CellFormatting;

            root.Controls.Add(dgvNotifications, 0, 2);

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
                Font                = new Font("Segoe UI", 10.5f),
                RowTemplate         = { Height = 36 },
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
                Font      = new Font("Segoe UI", 9.5f),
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

        private void CheckAndGenerateAlerts()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Low stock alerts
                string lowSql = "SELECT Name, StockQuantity, MinStockLevel FROM PRODUCTS WHERE StockQuantity > 0 AND StockQuantity <= MinStockLevel";
                using (var cmd = new SqlCommand(lowSql, conn))
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read())
                        InsertNotificationIfNew(conn, $"Low stock: '{rdr[0]}' — only {rdr[1]} left (min: {rdr[2]})", "LowStock");

                // Out of stock alerts
                string outSql = "SELECT Name FROM PRODUCTS WHERE StockQuantity <= 0";
                using (var cmd2 = new SqlCommand(outSql, conn))
                using (var rdr2 = cmd2.ExecuteReader())
                    while (rdr2.Read())
                        InsertNotificationIfNew(conn, $"Out of stock: '{rdr2[0]}' — needs restocking immediately!", "OutOfStock");

                // Low EasyLoad balance alerts
                string easyLowSql = "SELECT NetworkName, Balance FROM EASYLOAD_NETWORKS WHERE Balance < 500";
                using (var cmd3 = new SqlCommand(easyLowSql, conn))
                using (var rdr3 = cmd3.ExecuteReader())
                    while (rdr3.Read())
                        InsertNotificationIfNew(conn, $"Low EasyLoad balance: {rdr3[0]} — Rs. {rdr3[1]:N2} remaining", "LowBalance");
            }
            catch { }
        }

        private void InsertNotificationIfNew(SqlConnection conn, string message, string type)
        {
            // Only insert if same message not added today
            string chk = "SELECT COUNT(*) FROM NOTIFICATIONS WHERE Message=@msg AND CAST(Date AS DATE)=CAST(GETDATE() AS DATE)";
            using var chkCmd = new SqlCommand(chk, conn);
            chkCmd.Parameters.AddWithValue("@msg", message);
            if ((int)chkCmd.ExecuteScalar()! > 0) return;

            string ins = "INSERT INTO NOTIFICATIONS (Message, Date, Type, IsRead) VALUES (@msg, GETDATE(), @type, 0)";
            using var insCmd = new SqlCommand(ins, conn);
            insCmd.Parameters.AddWithValue("@msg",  message);
            insCmd.Parameters.AddWithValue("@type", type);
            insCmd.ExecuteNonQuery();
        }

        private void LoadNotifications()
        {
            dgvNotifications.Rows.Clear();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT NotificationId, Message, Date, Type, IsRead FROM NOTIFICATIONS ORDER BY Date DESC";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = cmd.ExecuteReader();
                int unread = 0;
                while (rdr.Read())
                {
                    bool isRead = rdr.GetBoolean(4);
                    string type = rdr.GetString(3);
                    string icon = type switch { "LowStock"=>"⚠️", "OutOfStock"=>"❌", "LowBalance"=>"📱", _=>"ℹ️" };
                    dgvNotifications.Rows.Add(icon, type, rdr[1], rdr.GetDateTime(2).ToString("dd MMM yyyy HH:mm"), isRead?"Read":"Unread", rdr.GetInt32(0));
                    if (!isRead) unread++;
                }
                lblUnread.Text = unread.ToString();
                lblUnread.ForeColor = unread > 0 ? Color.FromArgb(255,100,100) : Color.FromArgb(39,174,96);
            }
            catch { }
        }

        private void DgvN_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var statusCell = dgvNotifications.Rows[e.RowIndex].Cells["colNRead"];
            bool isRead = statusCell?.Value?.ToString() == "Read";
            if (!isRead)
            {
                dgvNotifications.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10.5f);
                if (dgvNotifications.Columns[e.ColumnIndex].Name == "colNRead" && e.CellStyle != null)
                    e.CellStyle.ForeColor = Color.FromArgb(255,150,0);
            }
            else
            {
                dgvNotifications.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(100,120,160);
                if (dgvNotifications.Columns[e.ColumnIndex].Name == "colNRead" && e.CellStyle != null)
                    e.CellStyle.ForeColor = Color.FromArgb(39,174,96);
            }
        }

        private void BtnMarkAllRead_Click(object? sender, EventArgs e)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("UPDATE NOTIFICATIONS SET IsRead=1 WHERE IsRead=0", conn);
                int updated = cmd.ExecuteNonQuery();
                LoadNotifications();
                MessageBox.Show($"{updated} notification(s) marked as read.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnClearRead_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Delete all read notifications?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM NOTIFICATIONS WHERE IsRead=1", conn);
                cmd.ExecuteNonQuery();
                LoadNotifications();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
