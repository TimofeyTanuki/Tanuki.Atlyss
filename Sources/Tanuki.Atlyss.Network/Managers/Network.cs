using Steamworks;
using System;
using System.Buffers;
using System.Runtime.InteropServices;
using Tanuki.Atlyss.Network.Components;
using Tanuki.Atlyss.Network.Providers;

namespace Tanuki.Atlyss.Network.Managers;

public sealed class Network
{
    private readonly ArrayPool<byte> arrayPool = ArrayPool<byte>.Shared;

    private readonly Steam steamProvider;
    private readonly Providers.SteamLobby steamLobbyProvider;
    private readonly SteamNetworkingMessagePoller steamNetworkMessagePoller;
    private readonly Registers.Packets packetRegistry;
    private readonly Types.Tanuki.Services services;
    private readonly Routers.Packets packetRouter;

    public bool PreventLobbyOwnerRateLimiting;
    public SteamNetworkingMessagePoller SteamNetworkMessagesPoller => steamNetworkMessagePoller;

    internal Network(
        Steam steamProvider,
        Providers.SteamLobby steamLobbyProvider,
        SteamNetworkingMessagePoller steamNetworkMessagePoller,
        Registers.Packets packetRegistry,
        Types.Tanuki.Services services,
        Routers.Packets packetRouter)
    {
        this.steamProvider = steamProvider;
        this.steamLobbyProvider = steamLobbyProvider;
        this.steamNetworkMessagePoller = steamNetworkMessagePoller;
        this.packetRegistry = packetRegistry;
        this.services = services;
        this.packetRouter = packetRouter;

        steamNetworkMessagePoller.OnSteamNetworkingMessageReceived += SteamNetworkMessageHandler;

        steamProvider.OnLobbyChatUpdate += OnLobbyChatUpdate;
        steamProvider.OnSteamRelayNetworkStatus += OnSteamRelayNetworkStatus;
        steamProvider.OnSteamNetworkingMessagesSessionRequest += OnSteamNetworkingMessagesSessionRequest;
        steamProvider.OnLobbyChatMsg += OnLobbyChatMsg;

        steamLobbyProvider.OnLobbyChanged += OnLobbyChanged;
    }

    private void OnLobbyChanged(CSteamID lobbyId)
    {
        bool isValidLobby = !lobbyId.Equals(CSteamID.Nil);

        steamNetworkMessagePoller.enabled = isValidLobby;

        if (isValidLobby)
            services.rateLimiter?.Reset();
    }

    private bool AddBandwidth(CSteamID sender, uint usage)
    {
        if (PreventLobbyOwnerRateLimiting && sender.Equals(steamLobbyProvider.OwnerSteamId))
            return true;

        return services.rateLimiter?.AddBandwidth(sender, usage) ?? true;
    }

    private void OnLobbyChatMsg(LobbyChatMsg_t lobbyChatMsg)
    {
        services.rateLimiter?.Tick();
        byte[] buffer = arrayPool.Rent(Tanuki.PACKET_MAX_SIZE);

        try
        {
            int size = SteamMatchmaking.GetLobbyChatEntry(steamLobbyProvider.SteamId, (int)lobbyChatMsg.m_iChatID, out CSteamID sender, buffer, Tanuki.PACKET_MAX_SIZE, out EChatEntryType _);

            if (!AddBandwidth(sender, (uint)size))
                return;

            packetRouter.ReceivePacket(sender, buffer.AsSpan(0, size));
        }
        finally
        {
            arrayPool.Return(buffer);
        }
    }

    private void OnSteamNetworkingMessagesSessionRequest(SteamNetworkingMessagesSessionRequest_t steamNetworkingMessagesSessionRequest)
    {
        CSteamID sender = steamNetworkingMessagesSessionRequest.m_identityRemote.GetSteamID();

        if (!steamLobbyProvider.IsLobbyMember(sender))
            return;

        services.rateLimiter?.Tick();

        if (!AddBandwidth(sender, 0))
            return;

        SteamNetworkingMessages.AcceptSessionWithUser(ref steamNetworkingMessagesSessionRequest.m_identityRemote);
    }

    private void OnSteamRelayNetworkStatus(SteamRelayNetworkStatus_t steamRelayNetworkStatus)
    {
        if (steamRelayNetworkStatus.m_eAvail != ESteamNetworkingAvailability.k_ESteamNetworkingAvailability_Current)
            return;

        steamProvider.OnSteamRelayNetworkStatus -= OnSteamRelayNetworkStatus;
        SteamNetworkingUtils.InitRelayNetworkAccess();
    }

    private void OnLobbyChatUpdate(LobbyChatUpdate_t lobbyChatUpdate)
    {
        if (steamLobbyProvider.SteamId.m_SteamID != lobbyChatUpdate.m_ulSteamIDLobby)
            return;

        EChatMemberStateChange state = (EChatMemberStateChange)lobbyChatUpdate.m_rgfChatMemberStateChange;

        if ((state & Providers.SteamLobby.CHAT_MEMBER_STATE_REMOVED_MASK) != 0)
            services.rateLimiter?.Reset(lobbyChatUpdate.m_ulSteamIDUserChanged);
    }

    private void SteamNetworkMessageHandler(SteamNetworkingMessage_t steamNetworkingMessage)
    {
        CSteamID sender = steamNetworkingMessage.m_identityPeer.GetSteamID();

        if (!steamLobbyProvider.IsLobbyMember(sender))
        {
            SteamNetworkingMessages.CloseSessionWithUser(ref steamNetworkingMessage.m_identityPeer);
            return;
        }

        services.rateLimiter?.Tick();

        int messageSize = steamNetworkingMessage.m_cbSize;

        if (messageSize < Tanuki.PACKET_SIGNATURE_SIZE)
            return;

        if (!AddBandwidth(sender, (uint)messageSize))
        {
            SteamNetworkingMessages.CloseSessionWithUser(ref steamNetworkingMessage.m_identityPeer);
            return;
        }

        byte[] buffer = arrayPool.Rent(messageSize);

        try
        {
            unsafe
            {
                fixed (byte* destination = &MemoryMarshal.GetReference(buffer))
                {
                    Buffer.MemoryCopy(
                        steamNetworkingMessage.m_pData.ToPointer(),
                        destination,
                        buffer.Length,
                        messageSize);
                }
            }

            packetRouter.ReceivePacket(sender, buffer.AsSpan(0, messageSize));
        }
        finally
        {
            arrayPool.Return(buffer);
        }
    }
}
