namespace UI.Features.Settings;

public sealed class SettingsState
{
    public const string Dark = "dark";
    public const string Light = "light";

    public string Theme { get; private set; } = Dark;

    public event Action? OnChange;

    public void SetTheme(string theme)
    {
        if (Theme == theme)
            return;

        Theme = theme;
        OnChange?.Invoke();
    }
}
