using Steamworks;
using System;
using System.Collections.Generic;
using Tanuki.Atlyss.API.Collections;

namespace Tanuki.Atlyss.Network.Providers;

public sealed class SteamLobby
{
    public const EChatMemberStateChange CHAT_MEMBER_STATE_REMOVED_MASK =
        EChatMemberStateChange.k_EChatMemberStateChangeLeft |
        EChatMemberStateChange.k_EChatMemberStateChangeDisconnected |
        EChatMemberStateChange.k_EChatMemberStateChangeKicked |
        EChatMemberStateChange.k_EChatMemberStateChangeBanned;

    private readonly Steam steamProvider;
    private readonly HashSet<ulong> currentLobbyMembers = [];
    private readonly ReadOnlyHashSet<ulong> currentLobbyMembersView;

    public Action<CSteamID>? OnLobbyChanged;

    private CSteamID steamId;
    private CSteamID ownerSteamId;

    public CSteamID SteamId => steamId;
    public CSteamID OwnerSteamId => ownerSteamId;
    public ReadOnlyHashSet<ulong> CurrentLobbyMembers => currentLobbyMembersView;

    internal SteamLobby(Steam steamProvider)
    {
        this.steamProvider = steamProvider;
        this.steamProvider.OnLobbyEnter += SteamProvider_OnLobbyEnter;
        this.steamProvider.OnLobbyChatUpdate += OnLobbyChatUpdate;
        Game.Patches.SteamLobby.Reset_LobbyQueueParams.OnPostfix += Reset_LobbyQueueParams_OnPostfix;
        Game.Patches.AtlyssNetworkManager.OnStopClient.OnPostfix += OnStopClient_OnPostfix;

        currentLobbyMembersView = new(currentLobbyMembers);
    }

    private void OnLobbyChatUpdate(LobbyChatUpdate_t lobbyChatUpdate)
    {
        if (steamId.Equals(CSteamID.Nil) || lobbyChatUpdate.m_ulSteamIDLobby != steamId.m_SteamID)
            return;

        EChatMemberStateChange newMemberState = (EChatMemberStateChange)lobbyChatUpdate.m_rgfChatMemberStateChange;

        if ((newMemberState & EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
            currentLobbyMembers.Add(lobbyChatUpdate.m_ulSteamIDUserChanged);
        else if ((newMemberState & CHAT_MEMBER_STATE_REMOVED_MASK) != 0)
            currentLobbyMembers.Remove(lobbyChatUpdate.m_ulSteamIDUserChanged);
    }

    private void AddCurrentLobbyMembers()
    {
        int memberCount = SteamMatchmaking.GetNumLobbyMembers(steamId);

        for (int index = 0; index < memberCount; index++)
        {
            CSteamID memberSteamId = SteamMatchmaking.GetLobbyMemberByIndex(steamId, index);
            currentLobbyMembers.Add(memberSteamId.m_SteamID);
        }
    }

    private void UpdateLobby(CSteamID newLobby)
    {
        if (steamId.Equals(newLobby))
            return;

        steamId = newLobby;
        ownerSteamId = steamId.Equals(CSteamID.Nil) ? CSteamID.Nil : SteamMatchmaking.GetLobbyOwner(steamId);

        currentLobbyMembers.Clear();

        if (!steamId.Equals(CSteamID.Nil))
            AddCurrentLobbyMembers();

        OnLobbyChanged?.Invoke(steamId);
    }

    private void OnStopClient_OnPostfix() => UpdateLobby(CSteamID.Nil);

    private void SteamProvider_OnLobbyEnter(LobbyEnter_t lobbyEnter)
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
        currentLobbyMembers.Contains(steamId);
}
