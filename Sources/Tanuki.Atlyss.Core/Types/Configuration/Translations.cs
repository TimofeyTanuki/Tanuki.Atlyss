using BepInEx.Configuration;

namespace Tanuki.Atlyss.Core.Types.Configuration;

internal sealed class Translations(ConfigFile configFile)
{
    private const string SECTION_NAME = "Translations";

    public ConfigEntry<string> PreferredLocales = configFile.Bind(SECTION_NAME, "PreferredLocales", "neutral, english, russian", "List of preferred locales in order of priority.");
}
