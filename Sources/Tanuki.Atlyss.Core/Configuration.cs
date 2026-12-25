using BepInEx.Configuration;

namespace Tanuki.Atlyss.Core;

internal sealed class Configuration
{
    public static Configuration Instance = null!;

    public Types.Configuration.Translations Language = null!;
    public Types.Configuration.Commands Commands = null!;
    public Types.Configuration.Network Network = null!;

    private Configuration() { }

    public static void Initialize() => Instance ??= new();

    public void Load(ConfigFile configFile)
    {
        Language = new Types.Configuration.Translations(configFile);
        Commands = new Types.Configuration.Commands(configFile);
        Network = new Types.Configuration.Network(configFile);
    }
}
