namespace UI.State;

public sealed class NavigationUiState
{
    public bool IsDetailOpen { get; private set; }

    public event Action? OnChange;

    public void SetDetailOpen(bool isOpen)
    {
        if (IsDetailOpen == isOpen)
            return;

        IsDetailOpen = isOpen;
        OnChange?.Invoke();
    }
}
