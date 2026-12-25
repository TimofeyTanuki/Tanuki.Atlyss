namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class Network
{
    private ushort steamNetworkMessagePollerBuffer;
    private ENetworkRateLimiter rateLimiter;
    private bool preventLobbyOwnerRateLimiting;
    private NetworkWindowRateLimiter windowRateLimiter;

    public ushort SteamNetworkMessagePollerBuffer { get => steamNetworkMessagePollerBuffer; internal set => steamNetworkMessagePollerBuffer = value; }
    public ENetworkRateLimiter RateLimiter { get => rateLimiter; internal set => rateLimiter = value; }
    public bool PreventLobbyOwnerRateLimiting { get => preventLobbyOwnerRateLimiting; internal set => preventLobbyOwnerRateLimiting = value; }
    public NetworkWindowRateLimiter WindowRateLimiter { get => windowRateLimiter; internal set => windowRateLimiter = value; }

    internal Network()
    {
        rateLimiter = ENetworkRateLimiter.Disabled;
        windowRateLimiter = new();
    }
}
