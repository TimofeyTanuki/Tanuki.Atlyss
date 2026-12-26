namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class Network : Section
{
    private ushort steamNetworkMessagePollerBuffer;
    private ENetworkRateLimiter rateLimiter;
    private bool preventLobbyOwnerRateLimiting;
    private NetworkWindowRateLimiter windowRateLimiter;

    public ushort SteamNetworkMessagePollerBuffer { get => steamNetworkMessagePollerBuffer; internal set => steamNetworkMessagePollerBuffer = value; }
    public ENetworkRateLimiter RateLimiter { get => rateLimiter; internal set => rateLimiter = value; }
    public bool PreventLobbyOwnerRateLimiting { get => preventLobbyOwnerRateLimiting; internal set => preventLobbyOwnerRateLimiting = value; }
    public NetworkWindowRateLimiter WindowRateLimiter { get => windowRateLimiter; internal set => windowRateLimiter = value; }

    internal Network(Providers.Settings settingsProvider) : base(settingsProvider)
    {
        rateLimiter = ENetworkRateLimiter.Disabled;
        windowRateLimiter = new();
    }

    protected override void Refresh()
    {
        Configuration.Network networkConfiguration = Configuration.Network;

        RateLimiter = networkConfiguration.RateLimiter.Value;
        WindowRateLimiter.Window = networkConfiguration.WindowRateLimiter_Window.Value;
        WindowRateLimiter.Bandwidth = networkConfiguration.WindowRateLimiter_Bandwidth.Value;
        PreventLobbyOwnerRateLimiting = networkConfiguration.PreventLobbyOwnerRateLimiting.Value;
        SteamNetworkMessagePollerBuffer = networkConfiguration.SteamNetworkMessagePollerBuffer.Value;
    }
}
