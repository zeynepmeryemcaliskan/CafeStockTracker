using System.Configuration;
using CafeStockTracker.Data;
using CafeStockTracker.Models;

namespace CafeStockTracker.Logic
{
    /// <summary>
    /// Login rules: empty fields are rejected, wrong attempts are counted and the
    /// app closes after the limit in App.config (MaxLoginAttempts, default 3).
    /// </summary>
    public class LoginService
    {
        public int MaxAttempts { get; }
        public int FailedAttempts { get; private set; }
        public int AttemptsLeft => MaxAttempts - FailedAttempts;
        public bool IsLocked => FailedAttempts >= MaxAttempts;

        public LoginService()
        {
            MaxAttempts = int.TryParse(ConfigurationManager.AppSettings["MaxLoginAttempts"], out int n) && n > 0 ? n : 3;
        }

        /// <summary>Returns the user, or null for a wrong name/password.</summary>
        public Staff Login(string username, string password)
        {
            Staff p = StaffRepo.Verify(username.Trim(), password);
            if (p == null)
            {
                FailedAttempts++;
                Logger.Info($"Failed login attempt: '{username}' ({FailedAttempts}/{MaxAttempts})");
            }
            else
            {
                Logger.Info($"Login: {p.Username} ({p.RoleName})");
            }
            return p;
        }
    }
}
