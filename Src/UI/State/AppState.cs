using UI.Features.Items;
using UI.Features.Settings;

namespace UI.State;

public sealed class AppState(ItemsState items, SettingsState settings, NavigationUiState navigation)
{
    public ItemsState Items => items;
    public SettingsState Settings => settings;
    public NavigationUiState Navigation => navigation;
}
