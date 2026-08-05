using AKR_Project.Models;

namespace AKR_Project.Services
{
    /// <summary>
    /// Static session holder. Set CurrentUser on successful login; clear on logout.
    /// </summary>
    public static class SessionManager
    {
        public static User? CurrentUser { get; private set; }

        public static void SetUser(User user)
        {
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }

        public static bool IsLoggedIn => CurrentUser != null;
    }
}
