namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class General
{
    private bool debug = false;

    public bool Debug { get => debug; internal set => debug = value; }
}
