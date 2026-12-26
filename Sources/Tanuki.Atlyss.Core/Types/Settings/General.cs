namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class General(Providers.Settings settingsProvider) : Section(settingsProvider)
{
    private bool debug = false;

    public bool Debug { get => debug; internal set => debug = value; }

    protected override void Refresh() =>
        Debug = Configuration.General.Debug.Value;
}
