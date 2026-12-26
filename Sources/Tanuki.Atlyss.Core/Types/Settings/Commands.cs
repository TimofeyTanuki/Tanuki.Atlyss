namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class Commands(Providers.Settings settingsProvider) : Section(settingsProvider)
{
    public const string DEFAULT_PREFIX = "/";
    public const byte PREFIX_MAX_LENGTH = 4;

    private string prefix = null!;

    public string Prefix { get => prefix; internal set => prefix = value; }

    protected override void Refresh()
    {
        Prefix = Configuration.Commands.Prefix.Value;

        if (Prefix.Length == 0 ||
            Prefix.Length > PREFIX_MAX_LENGTH)
        {
            Prefix = Types.Settings.Commands.DEFAULT_PREFIX;
            Configuration.Commands.Prefix.Value = Prefix;
        }
    }
}
