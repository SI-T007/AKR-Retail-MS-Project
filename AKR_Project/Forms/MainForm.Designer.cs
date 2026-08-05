namespace AKR_Project.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlTopBar;
        private Panel pnlContent;
        private Label lblAppName;
        private Label lblUserName;
        private Label lblCurrentModule;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────
            this.Text = "AKR Retail Management System";
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(15, 20, 40);
            this.Font = new Font("Segoe UI", 9.5f);
            this.FormClosed += (s, e) => Application.Exit();

            // ── Sidebar ───────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Location = new Point(0, 0),
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(18, 24, 48)
            };

            // App name in sidebar header
            lblAppName = new Label
            {
                Text = "AKR\nRetail System",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 0),
                Size = new Size(220, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(41, 128, 185)
            };

            // Divider
            var pnlDiv = new Panel { Location = new Point(0, 80), Size = new Size(220, 2), BackColor = Color.FromArgb(50, 70, 120) };

            // Sidebar menu items: (label, icon, tag)
            var menuItems = new (string Label, string Icon, string Tag)[]
            {
                ("Dashboard",     "🏠", "Dashboard"),
                ("Inventory",     "📦", "Inventory"),
                ("Categories",    "🏷️", "Categories"),
                ("Purchase",      "🛒", "Purchase"),
                ("Sales / POS",   "💳", "Sales"),
                ("EasyLoad",      "📱", "EasyLoad"),
                ("Bank / Cash",   "🏦", "Bank"),
                ("Print Shop",    "🖨️", "PrintShop"),
                ("Nadra E-Sah.",  "🪪", "ESahulat"),
                ("Reports",       "📊", "Reports"),
                ("Notifications", "🔔", "Notifications"),
                ("Backup",        "💾", "Backup"),
            };

            int yPos = 100;
            foreach (var item in menuItems)
            {
                var btn = CreateSidebarButton(item.Label, item.Icon, item.Tag, yPos);
                pnlSidebar.Controls.Add(btn);
                yPos += 54;
            }

            // Logout button at bottom of sidebar
            btnLogout = new Button
            {
                Text = "  🚪  Logout",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(255, 100, 100),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Bottom,
                Height = 50,
                Cursor = Cursors.Hand,
                Tag = "Logout"
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(60, 255, 50, 50);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.Transparent;
            btnLogout.Click += BtnLogout_Click;

            pnlSidebar.Controls.AddRange(new Control[] { lblAppName, pnlDiv, btnLogout });

            // ── Top Bar ───────────────────────────────────────────────────
            pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(22, 30, 58)
            };

            lblCurrentModule = new Label
            {
                Text = "DASHBOARD",
                Font = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 14)
            };

            lblUserName = new Label
            {
                Text = "👤 ADMIN",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(140, 180, 255),
                AutoSize = true,
                Location = new Point(1100, 18)
            };

            // Date/time in top bar
            var lblDateTime = new Label
            {
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(100, 140, 200),
                AutoSize = true,
                Location = new Point(800, 18)
            };
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  HH:mm");

            // Refresh time label every second
            var clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) => lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  HH:mm");
            clockTimer.Start();

            pnlTopBar.Controls.AddRange(new Control[] { lblCurrentModule, lblUserName, lblDateTime });

            // ── Content Panel ─────────────────────────────────────────────
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 20, 40),
                Padding = new Padding(15)
            };

            // ── Add to Form ────────────────────────────────────────────────
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlTopBar);
            this.Controls.Add(pnlSidebar);

            this.ResumeLayout(false);
        }

        private Button CreateSidebarButton(string label, string icon, string tag, int y)
        {
            var btn = new Button
            {
                Text = $"  {icon}  {label}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(180, 200, 240),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(0, y),
                Size = new Size(220, 50),
                Cursor = Cursors.Hand,
                Tag = tag
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) =>
            {
                if ((btn.BackColor != Color.FromArgb(41, 128, 185)))
                    btn.BackColor = Color.FromArgb(30, 255, 255, 255);
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn.BackColor != Color.FromArgb(41, 128, 185))
                    btn.BackColor = Color.Transparent;
            };
            btn.Click += (s, e) => NavigateTo(tag);
            return btn;
        }
    }
}
