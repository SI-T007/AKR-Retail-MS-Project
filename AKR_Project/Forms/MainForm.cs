using AKR_Project.Forms.Dashboard;
using AKR_Project.Forms.Inventory;
using AKR_Project.Forms.Purchase;
using AKR_Project.Forms.Sales;
using AKR_Project.Forms.EasyLoad;
using AKR_Project.Forms.Reports;
using AKR_Project.Forms.Backup;
using AKR_Project.Forms.Notifications;
using AKR_Project.Forms.Bank;
using AKR_Project.Forms.PrintShop;
using AKR_Project.Forms.ESahulat;
using AKR_Project.Services;

namespace AKR_Project.Forms
{
    public partial class MainForm : Form
    {
        private UserControl? _currentControl;

        public MainForm()
        {
            InitializeComponent();
            SetupForm();
            NavigateTo("Dashboard");
        }

        private void SetupForm()
        {
            lblUserName.Text = $"👤 {SessionManager.CurrentUser?.Username?.ToUpper() ?? "ADMIN"}";
        }

        public void NavigateTo(string module)
        {
            // Update sidebar button highlight
            HighlightMenu(module);
            lblCurrentModule.Text = module.ToUpper();

            // Dispose old control
            _currentControl?.Dispose();
            pnlContent.Controls.Clear();

            UserControl? ctrl = module switch
            {
                "Dashboard"     => new DashboardControl(),
                "Inventory"     => new InventoryControl(),
                "Categories"    => new CategoryControl(),
                "Purchase"      => new PurchaseControl(),
                "Sales"         => new SalesControl(),
                "EasyLoad"      => new EasyLoadControl(),
                "Bank"          => new BankControl(),
                "PrintShop"     => new PrintShopControl(),
                "ESahulat"      => new ESahulatControl(),
                "Reports"       => new ReportsControl(),
                "Notifications" => new NotificationsControl(),
                "Backup"        => new BackupControl(),
                _               => new DashboardControl()
            };

            _currentControl = ctrl;
            ctrl.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ctrl);
        }

        private void HighlightMenu(string module)
        {
            Color normal   = Color.Transparent;
            Color active   = Color.FromArgb(41, 128, 185);

            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = btn.Tag?.ToString() == module ? active : normal;
                }
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessionManager.Clear();
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
