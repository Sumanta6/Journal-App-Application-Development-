namespace Journalix.Services;

public class UIService
{
    public event Action? OnShowLogoutModal;
    public event Action? OnHideLogoutModal;
    public event Action? OnLogoutSuccess;

    public void ShowLogoutModal() => OnShowLogoutModal?.Invoke();
    public void HideLogoutModal() => OnHideLogoutModal?.Invoke();
    public void NotifyLogoutSuccess() => OnLogoutSuccess?.Invoke();
}
