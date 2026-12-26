using BepInEx.Logging;
using Steamworks;
using System;
using System.Buffers.Binary;
using Tanuki.Atlyss.API.Network.Packets;
using Tanuki.Atlyss.Network.Services;
using Tanuki.Atlyss.Network.Types.Packets;

namespace Tanuki.Atlyss.Network.Routers;

public sealed class Packets
{
    private readonly ManualLogSource manualLogSource;
    private readonly Registers.Packets packetRegistry;
    private readonly PacketProcessor packetProcessor;
    private readonly Providers.CurrentSteamLobby steamLobbyProvider;

    internal Packets(
        ManualLogSource manualLogSource,
        Registers.Packets packetRegistry,
        PacketProcessor packetProcessor,
        Providers.CurrentSteamLobby steamLobbyProvider)
    {
        this.manualLogSource = manualLogSource;
        this.packetRegistry = packetRegistry;
        this.packetProcessor = packetProcessor;
        this.steamLobbyProvider = steamLobbyProvider;
    }

    private bool CreatePackedPacket<TPacket>(TPacket packet, out PackedPacket packedPacket)
        where TPacket : Packet, new()
    {
        packedPacket = default;
        Type type = typeof(TPacket);

        if (!packetRegistry.PacketDescriptors.TryGetValue(type, out Descriptor descriptor))
        {
            manualLogSource.LogError($"Packet {type.FullName} isn't registered and can't be sent.");
            return false;
        }

        if (descriptor is not Descriptor<TPacket>)
        {
            manualLogSource.LogError($"Packet {type.FullName} doesn't match the expected registered type.");
            return false;
        }

        try
        {
            packedPacket = packetProcessor.Pack(descriptor, packet);
        }
        catch (Exception exception)
        {
            manualLogSource.LogError($"Failed to pack packet {type.FullName}.\nException:\n{exception.Message}\nStack trace:\n{exception.StackTrace}");
            return false;
        }

        if (packedPacket.Length > Tanuki.PACKET_MAX_SIZE)
        {
            manualLogSource.LogError($"Packet {type.FullName} exceeds the maximum allowed size of {Tanuki.PACKET_MAX_SIZE} bytes and can't be sent.");
            packedPacket.Dispose();
            return false;
        }

        return true;
    }

    public bool SendPacketToLobbyChat<TPacket>(TPacket packet)
        where TPacket : Packet, new()
    {
        if (!CreatePackedPacket(packet, out PackedPacket packedPacket))
            return false;

        try
        {
            return SteamMatchmaking.SendLobbyChatMsg(steamLobbyProvider.SteamId, packedPacket.ArraySegment.Array, packedPacket.Length);
        }
        finally
        {
            packedPacket.Dispose();
        }
    }

    public bool SendPacketToUser<TPacket>(CSteamID target, TPacket packet, int remoteChannel, out EResult steamResult)
        where TPacket : Packet, new()
    {
        steamResult = default;

        if (!CreatePackedPacket(packet, out PackedPacket packedPacket))
            return false;

        SteamNetworkingIdentity steamNetworkingIdentity = new();
        steamNetworkingIdentity.SetSteamID(target);

        try
        {
            unsafe
            {
                fixed (byte* data = packedPacket.ArraySegment.Array)
                    steamResult = SteamNetworkingMessages.SendMessageToUser(ref steamNetworkingIdentity, (IntPtr)data, (uint)packedPacket.Length, 0, remoteChannel);
            }
        }
        finally
        {
            packedPacket.Dispose();
        }

        return steamResult == EResult.k_EResultOK;
    }

    public bool SendPacketToUser<TPacket>(CSteamID target, TPacket packet, out EResult steamResult)
        where TPacket : Packet, new() => SendPacketToUser(target, packet, Tanuki.STEAM_NETWORKING_MESSAGE_CHANNEL, out steamResult);

    public void ReceivePacket(CSteamID sender, ReadOnlySpan<byte> data)
    {
        if (data.Length < Tanuki.PACKET_SIGNATURE_SIZE)
            return;

        ulong signature = BinaryPrimitives.ReadUInt64LittleEndian(data[..Tanuki.PACKET_SIGNATURE_SIZE]);

        if (!packetRegistry.HashMap.TryGetValue(signature, out Type packetType) ||
            !packetRegistry.PacketDescriptors.TryGetValue(packetType, out Descriptor descriptor))
            return;

        if (descriptor.isMuted)
            return;

        try
        {
            descriptor.ProcessPacket(packetProcessor, sender, data);
        }
        catch (Exception exception)
        {
            if (Tanuki.Instance.Debug)
                manualLogSource.LogError($"Failed to process packet {packetType.FullName}.\nException:\n{exception.Message}\nStack trace:\n{exception.StackTrace}");
        }
    }
}
