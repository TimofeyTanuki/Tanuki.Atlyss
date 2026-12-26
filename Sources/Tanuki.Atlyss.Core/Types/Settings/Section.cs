namespace Tanuki.Atlyss.Core.Types.Settings;

public abstract class Section
{
    internal static Core.Configuration Configuration => Core.Configuration.Instance;

    internal Section(Providers.Settings settingsProvider) =>
        settingsProvider.OnSettingsRefresh += Refresh;

    protected virtual void Refresh() { }
}
