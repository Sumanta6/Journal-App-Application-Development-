using Journalix.Data;
using Journalix.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;
using System.Security.Cryptography;
using System.Text;

namespace Journalix.Services;

public class AuthState
{
    private readonly JournalDbContext _db;

    private const string LoggedInUserKey = "journalix_logged_user_id";

    public int? CurrentUserId { get; private set; }
    public string? CurrentUserEmail { get; private set; }
    public int AutoLockMinutes { get; private set; } = 0;

    public bool IsAuthenticated => CurrentUserId.HasValue;

    public AuthState(JournalDbContext db)
    {
        _db = db;

        // Restore login on app start
        if (Preferences.ContainsKey(LoggedInUserKey))
        {
            CurrentUserId = Preferences.Get(LoggedInUserKey, 0);
            
            // Try to load email if authenticated
            if (CurrentUserId > 0)
            {
                var user = _db.Users.AsNoTracking().FirstOrDefault(u => u.Id == CurrentUserId);
                if (user != null)
                {
                    CurrentUserEmail = user.Email;
                    AutoLockMinutes = user.AutoLockMinutes;
                }
            }
        }
    }

    public async Task UpdateAutoLock(int minutes)
    {
        if (!IsAuthenticated) return;
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == CurrentUserId);
        if (user != null)
        {
            user.AutoLockMinutes = minutes;
            this.AutoLockMinutes = minutes;
            await _db.SaveChangesAsync();
        }
    }

    /* ===============================
       REGISTER
    =============================== */
    public async Task<bool> RegisterAsync(string email, string pin)
    {
        email = email.Trim().ToLower();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return false;

        var user = new User
        {
            Email = email,
            PinHash = Hash(pin)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return true;
    }


    /* ===============================
       LOGIN
    =============================== */
    public async Task<bool> LoginAsync(string email, string pin)
    {
        email = email.Trim().ToLower();
        var hash = Hash(pin);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.PinHash == hash);

        if (user == null)
            return false;

        CurrentUserId = user.Id;
        CurrentUserEmail = user.Email;
        Preferences.Set(LoggedInUserKey, user.Id);

        return true;
    }

    /* ===============================
       LOGOUT
    =============================== */
    public void Logout()
    {
        CurrentUserId = null;
        CurrentUserEmail = null;
        Preferences.Remove(LoggedInUserKey);
    }

    /* ===============================
       CHANGE PIN
    =============================== */
    public async Task<bool> ChangePin(string currentPin, string newPin)
    {
        if (!IsAuthenticated)
            return false;

        var user = await _db.Users.FindAsync(CurrentUserId);
        if (user == null)
            return false;

        if (user.PinHash != Hash(currentPin))
            return false;

        user.PinHash = Hash(newPin);
        await _db.SaveChangesAsync();

        return true;
    }

    /* ===============================
       HELPERS
    =============================== */
    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        return Convert.ToBase64String(
            sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
    }
}
