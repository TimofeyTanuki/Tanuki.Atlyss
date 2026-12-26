using BepInEx.Configuration;

namespace Tanuki.Atlyss.Core.Types.Configuration;

internal sealed class General(ConfigFile configFile)
{
    private const string SECTION_NAME = "General";

    public ConfigEntry<bool> Debug = configFile.Bind(SECTION_NAME, "Debug", false, "Features for debugging.");
}
