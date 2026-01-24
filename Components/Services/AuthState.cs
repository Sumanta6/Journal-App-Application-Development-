using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;

namespace Journalix.Services
{
    public class AuthState
    {
        private const string PinKey = "journalix_pin";

        public bool IsUnlocked { get; private set; }

        public AuthState()
        {
            // 🔒 ALWAYS require PIN on app start
            IsUnlocked = false;
        }

        /* ===============================
           UNLOCK
        =============================== */
        public bool Unlock(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4)
                return false;

            var storedHash = Preferences.Get(PinKey, string.Empty);

            // First run → set PIN
            if (string.IsNullOrEmpty(storedHash))
            {
                SavePin(pin);
                IsUnlocked = true;
                return true;
            }

            if (Hash(pin) == storedHash)
            {
                IsUnlocked = true;
                return true;
            }

            return false;
        }

        /* ===============================
           CHANGE PIN
        =============================== */
        public bool ChangePin(string currentPin, string newPin)
        {
            var storedHash = Preferences.Get(PinKey, string.Empty);

            if (Hash(currentPin) != storedHash)
                return false;

            SavePin(newPin);
            return true;
        }

        /* ===============================
           LOGOUT / LOCK
        =============================== */
        public void Lock()
        {
            IsUnlocked = false;
        }

        /* ===============================
           RESET (DEV / FORGOT PIN)
        =============================== */
        public void Reset()
        {
            Preferences.Remove(PinKey);
            IsUnlocked = false;
        }

        /* ===============================
           HELPERS
        =============================== */
        private void SavePin(string pin)
        {
            Preferences.Set(PinKey, Hash(pin));
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
