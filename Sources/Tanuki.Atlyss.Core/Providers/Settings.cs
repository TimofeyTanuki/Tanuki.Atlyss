using System;

namespace Tanuki.Atlyss.Core.Providers;

public sealed class Settings
{
    public event Action? OnSettingsRefresh;

    private readonly Types.Settings.General generalSection;
    private readonly Types.Settings.Translations translationSection;
    private readonly Types.Settings.Commands commandSection;
    private readonly Types.Settings.Network networkSection;

    public Types.Settings.General GeneralSection => generalSection;
    public Types.Settings.Translations TranslationSection => translationSection;
    public Types.Settings.Commands CommandSection => commandSection;
    public Types.Settings.Network NetworkSection => networkSection;

    internal Settings()
    {
        generalSection = new(this);
        translationSection = new(this);
        commandSection = new(this);
        networkSection = new(this);
    }

    internal void Refresh() => OnSettingsRefresh?.Invoke();
}