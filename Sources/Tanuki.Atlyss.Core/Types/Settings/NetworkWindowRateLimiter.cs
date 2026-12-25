namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class NetworkWindowRateLimiter
{
    private uint bandwidth;
    private float window;

    public uint Bandwidth { get => bandwidth; internal set => bandwidth = value; }
    public float Window { get => window; internal set => window = value; }

    internal NetworkWindowRateLimiter()
    {
        bandwidth = 0;
        window = 0f;
    }
}
