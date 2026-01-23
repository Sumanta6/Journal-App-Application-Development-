namespace Journalix.Services;

public class AuthState
{
    public bool IsUnlocked { get; private set; }

    private const string Pin = "1234";

    public bool Unlock(string input)
    {
        if (input == Pin)
        {
            IsUnlocked = true;
            return true;
        }
        return false;
    }

    public void Lock()
    {
        IsUnlocked = false;
    }
}
