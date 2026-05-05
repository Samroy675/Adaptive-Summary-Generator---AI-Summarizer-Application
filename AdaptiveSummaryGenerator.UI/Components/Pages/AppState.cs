namespace AdaptiveSummaryGenerator.UI.Services;

// Shared state injected into components that need to communicate with each other.
public class AppState
{
    private bool _showThoughtProcess;

    public bool ShowThoughtProcess
    {
        get => _showThoughtProcess;
        set
        {
            _showThoughtProcess = value;
            OnThoughtProcessChanged?.Invoke();
        }
    }

    public event Action? OnThoughtProcessChanged;
}
