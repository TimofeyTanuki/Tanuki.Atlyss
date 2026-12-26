using Steamworks;
using System;

namespace Tanuki.Atlyss.Network.Providers;

public sealed class Steam
{
    private bool callbackCreated = false;

    public event Action<SteamRelayNetworkStatus_t>? OnSteamRelayNetworkStatus;
    public event Action<SteamNetworkingMessagesSessionRequest_t>? OnSteamNetworkingMessagesSessionRequest;
    public event Action<GameLobbyJoinRequested_t>? OnGameLobbyJoinRequested;
    public event Action<LobbyEnter_t>? OnLobbyEnter;
    public event Action<LobbyChatMsg_t>? OnLobbyChatMsg;
    public event Action<LobbyDataUpdate_t>? OnLobbyDataUpdate;
    public event Action<LobbyChatUpdate_t>? OnLobbyChatUpdate;

    internal Steam() { }

    private void SteamRelayNetworkStatus(SteamRelayNetworkStatus_t steamRelayNetworkStatus) =>
        OnSteamRelayNetworkStatus?.Invoke(steamRelayNetworkStatus);

    private void SteamNetworkingMessagesSessionRequest(SteamNetworkingMessagesSessionRequest_t steamNetworkingMessagesSessionRequest) =>
        OnSteamNetworkingMessagesSessionRequest?.Invoke(steamNetworkingMessagesSessionRequest);

    private void GameLobbyJoinRequested(GameLobbyJoinRequested_t gameLobbyJoinRequested) =>
        OnGameLobbyJoinRequested?.Invoke(gameLobbyJoinRequested);

    private void LobbyEntered(LobbyEnter_t lobbyEnter) =>
        OnLobbyEnter?.Invoke(lobbyEnter);

    private void LobbyChatMessage(LobbyChatMsg_t lobbyChatMsg) =>
        OnLobbyChatMsg?.Invoke(lobbyChatMsg);

    private void LobbyDataUpdate(LobbyDataUpdate_t LobbyDataUpdate) =>
        OnLobbyDataUpdate?.Invoke(LobbyDataUpdate);

    private void LobbyChatUpdate(LobbyChatUpdate_t LobbyChatUpdate) =>
        OnLobbyChatUpdate?.Invoke(LobbyChatUpdate);

    public void CreateCallbacks()
    {
        if (callbackCreated)
            return;

        Callback<SteamRelayNetworkStatus_t>.Create(SteamRelayNetworkStatus);
        Callback<SteamNetworkingMessagesSessionRequest_t>.Create(SteamNetworkingMessagesSessionRequest);
        Callback<GameLobbyJoinRequested_t>.Create(GameLobbyJoinRequested);
        Callback<LobbyEnter_t>.Create(LobbyEntered);
        Callback<LobbyChatMsg_t>.Create(LobbyChatMessage);
        Callback<LobbyDataUpdate_t>.Create(LobbyDataUpdate);
        Callback<LobbyChatUpdate_t>.Create(LobbyChatUpdate);

        callbackCreated = true;
    }
}
