namespace Tanuki.Atlyss.Network.Types.Tanuki;

public sealed class Providers
{
    internal Network.Providers.Steam steam = null!;
    internal Network.Providers.CurrentSteamLobby currentSteamLobby = null!;
    internal Network.Providers.Packets packets = null!;

    public Network.Providers.Steam Steam => steam;
    public Network.Providers.CurrentSteamLobby CurrentSteamLobby => currentSteamLobby;
    public Network.Providers.Packets Packets => packets;

    internal Providers() { }
}
