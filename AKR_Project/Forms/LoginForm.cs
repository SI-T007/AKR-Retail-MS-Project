using AKR_Project.Services;

namespace AKR_Project.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new();
        private bool _passwordVisible = false;

        public LoginForm()
        {
            InitializeComponent();
            SetupEventHandlers();
            SetupWindowDragging();
        }

        private void SetupEventHandlers()
        {
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
            txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPassword.Focus(); };
            btnShowPass.Click += (s, e) => TogglePasswordVisibility();
            btnLogin.Click += BtnLogin_Click;
        }

        private void TogglePasswordVisibility()
        {
            _passwordVisible = !_passwordVisible;
            txtPassword.UseSystemPasswordChar = !_passwordVisible;
            btnShowPass.Text = _passwordVisible ? "🙈" : "👁";
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter username and password.");
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Authenticating...";

            try
            {
                var user = _authService.Login(username, password);
                if (user != null)
                {
                    SessionManager.SetUser(user);
                    var mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    ShowError("Invalid username or password. Please try again.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Login error: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "LOGIN";
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;

            // Auto-hide after 4 seconds
            var timer = new System.Windows.Forms.Timer { Interval = 4000 };
            timer.Tick += (s, e) => { lblError.Visible = false; timer.Stop(); };
            timer.Start();
        }

        // ── Custom Window Dragging Logic for Frameless UI ─────────────
        private Point _dragStartPoint;
        private bool _isDragging = false;

        private void SetupWindowDragging()
        {
            SetupDragControl(pnlBackground);
            SetupDragControl(pnlCard);
            SetupDragControl(lblBrand);
            SetupDragControl(lblBrandSub);
            SetupDragControl(lblWelcome);
            SetupDragControl(lblSignIn);
        }

        private void SetupDragControl(Control ctrl)
        {
            ctrl.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _isDragging = true;
                    _dragStartPoint = new Point(e.X, e.Y);
                }
            };
            ctrl.MouseMove += (s, e) =>
            {
                if (_isDragging)
                {
                    Point p = ctrl.PointToScreen(e.Location);
                    this.Location = new Point(p.X - _dragStartPoint.X, p.Y - _dragStartPoint.Y);
                }
            };
            ctrl.MouseUp += (s, e) => { _isDragging = false; };
        }
    }
}
