namespace AKR_Project.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        // UI Panels & Titlebar Buttons
        private Panel pnlBackground;
        private Panel pnlCard;
        private Button btnExit;
        private Button btnMin;

        // Brand Labels
        private Label lblBrand;
        private Label lblBrandSub;
        private Label lblBrandDesc;
        private Label lblVersion;

        // Login Card Controls
        private Label lblWelcome;
        private Label lblSignIn;
        private Label lblUsername;
        private Panel pnlUserWrap;
        private Label lblUserIcon;
        private TextBox txtUsername;
        private Label lblPassword;
        private Panel pnlPassWrap;
        private Label lblPassIcon;
        private TextBox txtPassword;
        private Button btnShowPass;
        private Label lblError;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form Configuration (Frameless Modern Window) ───────────────
            this.Text = "AKR Retail Management — Login";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // Frameless
            this.BackColor = Color.FromArgb(15, 20, 40);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Left Side: Tech Branding Sidebar Panel ────────────────────
            pnlBackground = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(460, 600),
                BackColor = Color.Transparent
            };
            pnlBackground.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Vertical dark tech gradient
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    pnlBackground.ClientRectangle,
                    Color.FromArgb(24, 33, 62),
                    Color.FromArgb(10, 14, 30),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, pnlBackground.ClientRectangle);
                }

                // Decorative modern geometric vector lines
                using (var pen = new Pen(Color.FromArgb(15, 255, 255, 255), 1))
                {
                    g.DrawEllipse(pen, new Rectangle(-60, -60, 420, 420));
                    g.DrawEllipse(pen, new Rectangle(-120, -120, 540, 540));
                }

                // Glowing blue background highlight spot
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    path.AddEllipse(new Rectangle(180, 250, 320, 320));
                    using (var pgb = new System.Drawing.Drawing2D.PathGradientBrush(path))
                    {
                        pgb.CenterColor = Color.FromArgb(28, 41, 128, 185);
                        pgb.SurroundColors = new Color[] { Color.Transparent };
                        g.FillPath(pgb, path);
                    }
                }
            };

            // Main Brand Title
            lblBrand = new Label
            {
                Text = "AKR",
                Font = new Font("Segoe UI Black", 76f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(70, 140),
                UseMnemonic = false
            };

            // Brand Sub-Header
            lblBrandSub = new Label
            {
                Text = "Retail and EasyLoad\nManagement System",
                Font = new Font("Segoe UI", 14f),
                ForeColor = Color.FromArgb(210, 255, 255, 255),
                AutoSize = true,
                Location = new Point(70, 280),
                UseMnemonic = false
            };

            // Brand Description bullet items
            lblBrandDesc = new Label
            {
                Text = "📦 Inventory  •  💰 POS  •  📱 EasyLoad\n📊 Reports  •  🔔 Alerts  •  💾 Backup",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(150, 220, 240, 255),
                AutoSize = true,
                Location = new Point(70, 370),
                UseMnemonic = false
            };

            // Version details
            lblVersion = new Label
            {
                Text = "Version 1.0  •  2026",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(100, 220, 240, 255),
                AutoSize = true,
                Location = new Point(70, 530),
                UseMnemonic = false
            };
            pnlBackground.Controls.AddRange(new Control[] { lblBrand, lblBrandSub, lblBrandDesc, lblVersion });

            // ── Right Side: Login Card Panel ─────────────────────────────
            pnlCard = new Panel
            {
                Location = new Point(460, 0),
                Size = new Size(540, 600),
                BackColor = Color.FromArgb(20, 26, 48)
            };

            // Custom Title Control Panel (Exit & Min Buttons)
            btnExit = new Button
            {
                Text = "✕",
                Location = new Point(494, 10),
                Size = new Size(36, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 11f),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.MouseEnter += (s, e) => { btnExit.BackColor = Color.FromArgb(231, 76, 60); };
            btnExit.MouseLeave += (s, e) => { btnExit.BackColor = Color.Transparent; };
            btnExit.Click += (s, e) => Application.Exit();

            btnMin = new Button
            {
                Text = "─",
                Location = new Point(458, 10),
                Size = new Size(36, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 11f),
                Cursor = Cursors.Hand
            };
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.MouseEnter += (s, e) => { btnMin.BackColor = Color.FromArgb(45, 55, 85); };
            btnMin.MouseLeave += (s, e) => { btnMin.BackColor = Color.Transparent; };
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            pnlCard.Controls.AddRange(new Control[] { btnExit, btnMin });

            // Welcome texts
            lblWelcome = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI Black", 24f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(70, 90),
                UseMnemonic = false
            };
            lblSignIn = new Label
            {
                Text = "Sign in to your account",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(140, 160, 200),
                AutoSize = true,
                Location = new Point(70, 140),
                UseMnemonic = false
            };

            // Username section
            lblUsername = new Label
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 140, 220),
                AutoSize = true,
                Location = new Point(70, 200),
                UseMnemonic = false
            };

            pnlUserWrap = new Panel
            {
                Location = new Point(70, 222),
                Size = new Size(400, 46),
                BackColor = Color.FromArgb(30, 38, 68)
            };
            lblUserIcon = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI Symbol", 11f),
                ForeColor = Color.FromArgb(130, 150, 190),
                Location = new Point(12, 12),
                Size = new Size(22, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            txtUsername = new TextBox
            {
                Location = new Point(38, 12),
                Size = new Size(350, 22),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(30, 38, 68),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                PlaceholderText = "Enter username"
            };
            pnlUserWrap.Controls.AddRange(new Control[] { lblUserIcon, txtUsername });
            
            // Add custom active outline painting for username field
            pnlUserWrap.Paint += (s, e) =>
            {
                bool focused = txtUsername.Focused;
                Color border = focused ? Color.FromArgb(41, 128, 185) : Color.FromArgb(50, 65, 110);
                using var pen = new Pen(border, focused ? 2 : 1);
                e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, pnlUserWrap.Width - 1, pnlUserWrap.Height - 1));
            };
            txtUsername.GotFocus += (s, e) => pnlUserWrap.Invalidate();
            txtUsername.LostFocus += (s, e) => pnlUserWrap.Invalidate();

            // Password section
            lblPassword = new Label
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 140, 220),
                AutoSize = true,
                Location = new Point(70, 288),
                UseMnemonic = false
            };

            pnlPassWrap = new Panel
            {
                Location = new Point(70, 310),
                Size = new Size(400, 46),
                BackColor = Color.FromArgb(30, 38, 68)
            };
            lblPassIcon = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI Symbol", 11f),
                ForeColor = Color.FromArgb(130, 150, 190),
                Location = new Point(12, 12),
                Size = new Size(22, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            txtPassword = new TextBox
            {
                Location = new Point(38, 12),
                Size = new Size(320, 22),
                Font = new Font("Segoe UI", 11f),
                BackColor = Color.FromArgb(30, 38, 68),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                UseSystemPasswordChar = true,
                PlaceholderText = "Enter password"
            };
            btnShowPass = new Button
            {
                Text = "👁",
                Location = new Point(364, 8),
                Size = new Size(30, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(140, 160, 200),
                Font = new Font("Segoe UI Symbol", 11f),
                Cursor = Cursors.Hand
            };
            btnShowPass.FlatAppearance.BorderSize = 0;
            pnlPassWrap.Controls.AddRange(new Control[] { lblPassIcon, txtPassword, btnShowPass });

            // Add custom active outline painting for password field
            pnlPassWrap.Paint += (s, e) =>
            {
                bool focused = txtPassword.Focused;
                Color border = focused ? Color.FromArgb(41, 128, 185) : Color.FromArgb(50, 65, 110);
                using var pen = new Pen(border, focused ? 2 : 1);
                e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, pnlPassWrap.Width - 1, pnlPassWrap.Height - 1));
            };
            txtPassword.GotFocus += (s, e) => pnlPassWrap.Invalidate();
            txtPassword.LostFocus += (s, e) => pnlPassWrap.Invalidate();

            // Error Label
            lblError = new Label
            {
                Location = new Point(70, 368),
                Size = new Size(400, 24),
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = Color.FromArgb(255, 80, 100),
                Text = "",
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = false
            };

            // Login Button
            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(70, 400),
                Size = new Size(400, 50),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(41, 128, 185);

            

            pnlCard.Controls.AddRange(new Control[]
            {
                lblWelcome, lblSignIn,
                lblUsername, pnlUserWrap,
                lblPassword, pnlPassWrap,
                lblError, btnLogin
            });

            // ── Add panels to Form ─────────────────────────────────────────
            this.Controls.AddRange(new Control[] { pnlBackground, pnlCard });

            this.ResumeLayout(false);
        }
    }
}
