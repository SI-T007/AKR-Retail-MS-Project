using AKR_Project.Database;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Forms.Backup
{
    public class BackupControl : UserControl
    {
        private DataGridView dgvBackups = null!;
        private Label lblLastBackup = null!, lblStatus = null!;
        private System.Windows.Forms.Timer _autoBackupTimer = null!;

        public BackupControl()
        {
            InitializeUI();
            LoadBackupHistory();
            SetupAutoBackupTimer();
            CheckAndRunDailyBackup();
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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));  // 1 Status Panel
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 2 Buttons Flow Panel
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 Split Info/Grid Panel

            // Title
            root.Controls.Add(new Label
            {
                Text      = "💾  Backup & Restore System",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Status Panel
            var pnlStatus = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22, 30, 58), Margin = new Padding(0, 0, 0, 8) };
            pnlStatus.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(39, 174, 96) });
            
            var lblLastTitle = new Label { Text = "Last Backup:", Font = new Font("Segoe UI Semibold", 11f), ForeColor = Color.FromArgb(140, 180, 255), AutoSize = true, Location = new Point(20, 25) };
            lblLastBackup = new Label { Text = "Never", Font = new Font("Segoe UI", 11.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(130, 24) };
            lblStatus = new Label { Text = "✅ Auto-backup is enabled (daily)", Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(39, 174, 96), AutoSize = true, Location = new Point(20, 55) };
            pnlStatus.Controls.AddRange(new Control[] { lblLastTitle, lblLastBackup, lblStatus });
            root.Controls.Add(pnlStatus, 0, 1);

            // Buttons Flow Panel
            var flowButtons = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 4),
                Margin        = new Padding(0, 0, 0, 8)
            };

            var btnManual = MakeBtn("💾  Manual Backup Now", Color.FromArgb(41, 128, 185));
            btnManual.Size = new Size(200, 42);
            btnManual.Click += BtnManualBackup_Click;

            var btnChooseDir = MakeBtn("📁  Change Backup Folder", Color.FromArgb(52, 73, 94));
            btnChooseDir.Size = new Size(200, 42);
            btnChooseDir.Click += BtnChooseDir_Click;

            var btnRefresh = MakeBtn("🔄  Refresh History", Color.FromArgb(142, 68, 173));
            btnRefresh.Size = new Size(160, 42);
            btnRefresh.Click += (s, e) => LoadBackupHistory();

            var btnDelete = MakeBtn("🗑️  Delete Selected", Color.FromArgb(192, 57, 43));
            btnDelete.Size = new Size(160, 42);
            btnDelete.Click += BtnDeleteBackup_Click;

            flowButtons.Controls.AddRange(new Control[] { btnManual, btnChooseDir, btnRefresh, btnDelete });
            root.Controls.Add(flowButtons, 0, 2);

            // Split Panel (Info on left, Grid on right)
            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38)); // Left: Info panel
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62)); // Right: History Grid
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Info Panel
            var pnlInfo = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22, 30, 58), Margin = new Padding(0, 0, 6, 0) };
            pnlInfo.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(41, 128, 185) });
            var lblInfoTitle = new Label { Text = "ℹ️  Backup Information", Font = new Font("Segoe UI Black", 11f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 18) };
            var infoText = new Label
            {
                Text = "• Backups are stored as SQL .bak files\n" +
                       "• Auto-backup runs once daily\n" +
                       "• Default location: Desktop\\AKR_Backups\\\n" +
                       "• Format: AKR_RetailDB_YYYYMMDD_HHMMSS.bak\n" +
                       "• Old backups are preserved\n" +
                       "• To restore: use SQL Server Management Studio\n" +
                       "  and restore from the .bak file",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(160, 180, 220),
                AutoSize = true,
                Location = new Point(15, 50)
            };
            pnlInfo.Controls.AddRange(new Control[] { lblInfoTitle, infoText });
            split.Controls.Add(pnlInfo, 0, 0);

            // Grid Panel
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22, 30, 58), Margin = new Padding(6, 0, 0, 0) };
            pnlGrid.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(142, 68, 173) });
            
            var tblGrid = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tblGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Header title
            tblGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Grid

            tblGrid.Controls.Add(new Label { Text = "📋  Backup History", Font = new Font("Segoe UI Black", 11f, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);

            dgvBackups = MakeGrid();
            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBId",   HeaderText = "ID",        Width = 55 });
            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBDate", HeaderText = "Date",      Width = 180 });
            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBFile", HeaderText = "File Path", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            tblGrid.Controls.Add(dgvBackups, 0, 1);

            pnlGrid.Controls.Add(tblGrid);
            split.Controls.Add(pnlGrid, 1, 0);

            root.Controls.Add(split, 0, 3);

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
                RowTemplate         = { Height = 34 },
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
                Font      = new Font("Segoe UI", 10f),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 8, 0),
                AutoSize  = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        private string GetDefaultBackupFolder()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "AKR_Backups");
            Directory.CreateDirectory(folder);
            return folder;
        }

        private void RunBackup(string folder)
        {
            string fileName = $"AKR_RetailDB_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string filePath = Path.Combine(folder, fileName);

            string backupSql = $"BACKUP DATABASE AKR_RetailDB TO DISK = N'{filePath}' WITH FORMAT, INIT, NAME = N'AKR_RetailDB Full Backup'";

            var builder = new SqlConnectionStringBuilder(DatabaseHelper.ConnectionString) { InitialCatalog = "master" };
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(backupSql, conn) { CommandTimeout = 120 };
            cmd.ExecuteNonQuery();

            // Record in DB
            using var appConn = DatabaseHelper.GetConnection();
            appConn.Open();
            using var insCmd = new SqlCommand("INSERT INTO BACKUPS (FilePath, Date) VALUES (@fp, GETDATE())", appConn);
            insCmd.Parameters.AddWithValue("@fp", filePath);
            insCmd.ExecuteNonQuery();
        }

        private void CheckAndRunDailyBackup()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT COUNT(*) FROM BACKUPS WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE)";
                using var cmd = new SqlCommand(sql, conn);
                int todayCount = (int)cmd.ExecuteScalar()!;
                if (todayCount == 0)
                {
                    RunBackup(GetDefaultBackupFolder());
                    LoadBackupHistory();
                    lblStatus.Text = $"✅ Auto-backup completed at {DateTime.Now:HH:mm}";
                }
            }
            catch { lblStatus.Text = "⚠️ Auto-backup skipped (DB not ready)"; }
        }

        private void SetupAutoBackupTimer()
        {
            _autoBackupTimer = new System.Windows.Forms.Timer { Interval = 3600000 }; // Every hour check
            _autoBackupTimer.Tick += (s, e) => CheckAndRunDailyBackup();
            _autoBackupTimer.Start();
        }

        private void LoadBackupHistory()
        {
            dgvBackups.Rows.Clear();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("SELECT BackupId, Date, FilePath FROM BACKUPS ORDER BY Date DESC", conn);
                using var rdr = cmd.ExecuteReader();
                bool first = true;
                while (rdr.Read())
                {
                    dgvBackups.Rows.Add(rdr[0], rdr.GetDateTime(1).ToString("dd MMM yyyy  HH:mm:ss"), rdr[2]);
                    if (first) { lblLastBackup.Text = rdr.GetDateTime(1).ToString("dd MMM yyyy  HH:mm:ss"); first = false; }
                }
                if (first) lblLastBackup.Text = "Never";
            }
            catch { }
        }

        private void BtnManualBackup_Click(object? sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "⏳ Creating backup...";
                Application.DoEvents();
                RunBackup(GetDefaultBackupFolder());
                LoadBackupHistory();
                lblStatus.Text = $"✅ Backup completed at {DateTime.Now:HH:mm:ss}";
                MessageBox.Show($"Backup created successfully!\nSaved to: {GetDefaultBackupFolder()}", "Backup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Backup failed:\n{ex.Message}", "Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error); lblStatus.Text = "❌ Backup failed"; }
        }

        private void BtnChooseDir_Click(object? sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog { Description = "Select Backup Folder", SelectedPath = GetDefaultBackupFolder() };
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                var confirm = MessageBox.Show($"Run backup to:\n{fbd.SelectedPath}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    try { RunBackup(fbd.SelectedPath); LoadBackupHistory(); MessageBox.Show("Backup complete!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                    catch (Exception ex) { MessageBox.Show($"Backup failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnDeleteBackup_Click(object? sender, EventArgs e)
        {
            if (dgvBackups.SelectedRows.Count == 0) { MessageBox.Show("Select a backup to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            int id = (int)dgvBackups.SelectedRows[0].Cells["colBId"].Value;
            string filePath = dgvBackups.SelectedRows[0].Cells["colBFile"].Value?.ToString() ?? "";
            var confirm = MessageBox.Show($"Delete backup record?\n{filePath}", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM BACKUPS WHERE BackupId=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                if (File.Exists(filePath)) File.Delete(filePath);
                LoadBackupHistory();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _autoBackupTimer?.Stop();
            base.Dispose(disposing);
        }
    }
}
