using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Journalix.Services;

public class InactivityService : IDisposable
{
    private readonly AuthState _authState;
    private readonly NavigationManager _nav;
    private readonly IJSRuntime _js;
    
    private DotNetObjectReference<InactivityService>? _selfReference;
    private System.Timers.Timer? _timer;
    private DateTime _lastActivity;

    public event Action? OnLockApp;

    public InactivityService(AuthState authState, NavigationManager nav, IJSRuntime js)
    {
        _authState = authState;
        _nav = nav;
        _js = js;
        _lastActivity = DateTime.Now;
    }

    public async Task InitializeAsync()
    {
        _selfReference = DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("window.inactivity.init", _selfReference);
        StartTimer();
    }

    [JSInvokable]
    public void ResetTimer()
    {
        _lastActivity = DateTime.Now;
    }

    private void StartTimer()
    {
        _timer?.Dispose();
        _timer = new System.Timers.Timer(10000); // Check every 10 seconds
        _timer.Elapsed += (s, e) => CheckInactivity();
        _timer.AutoReset = true;
        _timer.Enabled = true;
    }

    private void CheckInactivity()
    {
        if (!_authState.IsAuthenticated) return;

        var duration = _authState.AutoLockMinutes;
        if (duration <= 0) return;

        var inactiveTime = DateTime.Now - _lastActivity;
        if (inactiveTime.TotalMinutes >= duration)
        {
            _timer?.Stop();
            OnLockApp?.Invoke();
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _selfReference?.Dispose();
    }
}
