using Steamworks;
using System;
using System.Collections.Generic;
using Tanuki.Atlyss.API.Collections;

namespace Tanuki.Atlyss.Network.Providers;

public sealed class CurrentSteamLobby
{
    private readonly Steam steamProvider;
    private readonly HashSet<ulong> lobbyMembers = [];
    private readonly ReadOnlyHashSet<ulong> lobbyMembersView;

    public event Action<CSteamID>? OnLobbyChanged;
    public event Action<LobbyChatUpdate_t>? OnLobbyChatUpdate;
    public event Action<SteamNetworkingMessagesSessionRequest_t>? OnSteamNetworkingMessagesSessionRequest;
    public event Action<LobbyChatMsg_t>? OnLobbyChatMsg;

    private CSteamID steamId;
    private CSteamID ownerSteamId;

    public CSteamID SteamId => steamId;
    public CSteamID OwnerSteamId => ownerSteamId;
    public ReadOnlyHashSet<ulong> CurrentLobbyMembers => lobbyMembersView;

    internal CurrentSteamLobby(Steam steamProvider)
    {
        this.steamProvider = steamProvider;
        this.steamProvider.OnLobbyEnter += LobbyEnterHandler;
        this.steamProvider.OnLobbyChatUpdate += LobbyChatUpdateHandler;
        this.steamProvider.OnSteamNetworkingMessagesSessionRequest += SteamNetworkingMessagesSessionRequestHandler;
        this.steamProvider.OnLobbyChatMsg += LobbyChatMsgHandler;
        Game.Patches.SteamLobby.Reset_LobbyQueueParams.OnPostfix += Reset_LobbyQueueParams_OnPostfix;
        Game.Patches.AtlyssNetworkManager.OnStopClient.OnPostfix += OnStopClient_OnPostfix;

        lobbyMembersView = new(lobbyMembers);
    }

    private void LobbyChatMsgHandler(LobbyChatMsg_t lobbyChatMsg)
    {
        if (steamId.m_SteamID != lobbyChatMsg.m_ulSteamIDLobby)
            return;

        OnLobbyChatMsg?.Invoke(lobbyChatMsg);
    }

    private void SteamNetworkingMessagesSessionRequestHandler(SteamNetworkingMessagesSessionRequest_t steamNetworkingMessagesSessionRequest)
    {
        CSteamID sender = steamNetworkingMessagesSessionRequest.m_identityRemote.GetSteamID();

        if (!IsLobbyMember(sender))
            return;

        OnSteamNetworkingMessagesSessionRequest?.Invoke(steamNetworkingMessagesSessionRequest);
    }

    private void LobbyChatUpdateHandler(LobbyChatUpdate_t lobbyChatUpdate)
    {
        if (lobbyChatUpdate.m_ulSteamIDLobby != steamId.m_SteamID)
            return;

        EChatMemberStateChange newMemberState = (EChatMemberStateChange)lobbyChatUpdate.m_rgfChatMemberStateChange;

        if ((newMemberState & EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
            lobbyMembers.Add(lobbyChatUpdate.m_ulSteamIDUserChanged);
        else if ((newMemberState & Constants.Steamworks.CHAT_MEMBER_STATE_REMOVED_MASK) != 0)
            lobbyMembers.Remove(lobbyChatUpdate.m_ulSteamIDUserChanged);

        OnLobbyChatUpdate?.Invoke(lobbyChatUpdate);
    }

    private void AddCurrentLobbyMembers()
    {
        int memberCount = SteamMatchmaking.GetNumLobbyMembers(steamId);

        for (int index = 0; index < memberCount; index++)
        {
            CSteamID memberSteamId = SteamMatchmaking.GetLobbyMemberByIndex(steamId, index);
            lobbyMembers.Add(memberSteamId.m_SteamID);
        }
    }

    private void UpdateLobby(CSteamID newLobby)
    {
        if (steamId.Equals(newLobby))
            return;

        steamId = newLobby;
        ownerSteamId = steamId.Equals(CSteamID.Nil) ? CSteamID.Nil : SteamMatchmaking.GetLobbyOwner(steamId);

        lobbyMembers.Clear();

        if (!steamId.Equals(CSteamID.Nil))
            AddCurrentLobbyMembers();

        OnLobbyChanged?.Invoke(steamId);
    }

    private void OnStopClient_OnPostfix() => UpdateLobby(CSteamID.Nil);

    private void LobbyEnterHandler(LobbyEnter_t lobbyEnter)
    {
        if (lobbyEnter.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
            return;

        UpdateLobby(new(lobbyEnter.m_ulSteamIDLobby));
    }

    private void Reset_LobbyQueueParams_OnPostfix() =>
        UpdateLobby(CSteamID.Nil);

    public bool IsLobbyMember(CSteamID steamId) =>
        IsLobbyMember(steamId.m_SteamID);

    public bool IsLobbyMember(ulong steamId) =>
        lobbyMembers.Contains(steamId);
}
