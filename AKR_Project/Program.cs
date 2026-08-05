using AKR_Project.Database;
using AKR_Project.Forms;

namespace AKR_Project
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database initialization failed:\n\n{ex.Message}\n\nPlease ensure SQL Server LocalDB is installed.\n\nInstall via: Visual Studio Installer → Individual Components → SQL Server Express LocalDB",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}