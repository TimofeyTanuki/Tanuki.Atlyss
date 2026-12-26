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

    private readonly CurrentSteamLobby steamActiveLobbyProvider;
    private readonly SteamNetworkingMessagePoller steamNetworkMessagePoller;
    private readonly Types.Tanuki.Services services;
    private readonly Routers.Packets packetRouter;

    public bool PreventLobbyOwnerRateLimiting;
    public SteamNetworkingMessagePoller SteamNetworkMessagesPoller => steamNetworkMessagePoller;

    internal Network(
        CurrentSteamLobby steamActiveLobbyProvider,
        SteamNetworkingMessagePoller steamNetworkMessagePoller,
        Types.Tanuki.Services services,
        Routers.Packets packetRouter)
    {
        this.steamActiveLobbyProvider = steamActiveLobbyProvider;
        this.steamNetworkMessagePoller = steamNetworkMessagePoller;
        this.services = services;
        this.packetRouter = packetRouter;

        steamNetworkMessagePoller.OnSteamNetworkingMessageReceived += SteamNetworkMessageHandler;

        steamActiveLobbyProvider.OnLobbyChanged += OnLobbyChanged;
        steamActiveLobbyProvider.OnLobbyChatUpdate += OnActiveLobbyChatUpdate;
        steamActiveLobbyProvider.OnSteamNetworkingMessagesSessionRequest += OnSteamNetworkingMessagesSessionRequest;
        steamActiveLobbyProvider.OnLobbyChatMsg += OnLobbyChatMsg;
    }

    private void OnLobbyChanged(CSteamID lobbyId)
    {
        bool isValidLobby = !lobbyId.Equals(CSteamID.Nil);

        steamNetworkMessagePoller.enabled = isValidLobby;
        services.rateLimiter?.Reset();

        if (!isValidLobby)
            return;

        SteamNetworkingUtils.InitRelayNetworkAccess();
    }

    private bool AddBandwidth(CSteamID sender, uint usage)
    {
        if (PreventLobbyOwnerRateLimiting && sender.Equals(steamActiveLobbyProvider.OwnerSteamId))
            return true;

        return services.rateLimiter?.AddBandwidth(sender, usage) ?? true;
    }

    private void OnLobbyChatMsg(LobbyChatMsg_t lobbyChatMsg)
    {
        if (lobbyChatMsg.m_ulSteamIDUser == SteamUser.GetSteamID().m_SteamID)
            return;

        services.rateLimiter?.Tick();

        byte[] buffer = arrayPool.Rent(Tanuki.PACKET_MAX_SIZE);
        int size = SteamMatchmaking.GetLobbyChatEntry(steamActiveLobbyProvider.SteamId, (int)lobbyChatMsg.m_iChatID, out CSteamID sender, buffer, Tanuki.PACKET_MAX_SIZE, out EChatEntryType _);

        try
        {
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

        services.rateLimiter?.Tick();

        if (!AddBandwidth(sender, 0))
            return;

        SteamNetworkingMessages.AcceptSessionWithUser(ref steamNetworkingMessagesSessionRequest.m_identityRemote);
    }

    private void OnActiveLobbyChatUpdate(LobbyChatUpdate_t lobbyChatUpdate)
    {
        EChatMemberStateChange state = (EChatMemberStateChange)lobbyChatUpdate.m_rgfChatMemberStateChange;

        if ((state & Constants.Steamworks.CHAT_MEMBER_STATE_REMOVED_MASK) != 0)
            services.rateLimiter?.Reset(lobbyChatUpdate.m_ulSteamIDUserChanged);
    }

    private void SteamNetworkMessageHandler(SteamNetworkingMessage_t steamNetworkingMessage)
    {
        CSteamID sender = steamNetworkingMessage.m_identityPeer.GetSteamID();

        if (!steamActiveLobbyProvider.IsLobbyMember(sender))
        {
            SteamNetworkingMessages.CloseSessionWithUser(ref steamNetworkingMessage.m_identityPeer);
            return;
        }

        int messageSize = steamNetworkingMessage.m_cbSize;

        services.rateLimiter?.Tick();

        if (!AddBandwidth(sender, (uint)messageSize))
        {
            SteamNetworkingMessages.CloseSessionWithUser(ref steamNetworkingMessage.m_identityPeer);
            return;
        }

        if (messageSize < Tanuki.PACKET_SIGNATURE_SIZE || messageSize > Tanuki.PACKET_MAX_SIZE)
            return;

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
