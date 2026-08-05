using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepo = new();

        /// <summary>
        /// Validates credentials. Returns the User on success, null on failure.
        /// </summary>
        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = _userRepo.GetUserByUsername(username.Trim());
            if (user == null) return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }

        /// <summary>
        /// Changes the current admin password.
        /// </summary>
        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var user = _userRepo.GetUserByUsername(SessionManager.CurrentUser?.Username ?? "");
            if (user == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            return _userRepo.UpdatePassword(userId, newHash);
        }
    }
}
