using BepInEx.Configuration;

namespace Tanuki.ExamplePlugin;

internal sealed class Configuration
{
    public static Configuration Instance = null!;

    public static void Initialize(ConfigFile configFile)
    {
        if (Instance is not null)
            return;

        Instance = new(configFile);
    }

    private Configuration(ConfigFile configFile)
    {

    }
}
