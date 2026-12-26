using Steamworks;

namespace Tanuki.Atlyss.API.Network;

public interface IRateLimiter
{
    public void Tick();
    public bool AddBandwidth(CSteamID sender, uint usage);
    public void Reset(ulong sender);
    public void Reset();
}
