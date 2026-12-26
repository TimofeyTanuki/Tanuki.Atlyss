using BepInEx.Logging;
using Steamworks;
using System;
using UnityEngine;

namespace Tanuki.Atlyss.Network;

/// <summary>
/// This module is initialized automatically from the core.
/// </summary>
/// <remarks>
/// Manually calling <see cref="Initialize"/> isn't recommended.
/// </remarks>
public sealed class Tanuki
{
    public const string MODULE_NAME = "Tanuki.Atlyss.Network";

    /// <summary>
    /// The <see cref="SteamNetworking"/> channel ID used by <see cref="Network"/>.
    /// </summary>
    public const int STEAM_NETWORKING_MESSAGE_CHANNEL = 130523;

    /// <summary>
    /// The fixed length of the packet signature.
    /// </summary>
    public const int PACKET_SIGNATURE_SIZE = sizeof(ulong);

    /// <summary>
    /// Equivalent to the maximum message length that can be sent via <see cref="Steamworks"/>.
    /// </summary>
    /// <remarks>
    /// <see href="https://partner.steamgames.com/doc/api/isteammatchmaking"/>
    /// </remarks>
    public const int PACKET_MAX_SIZE = 4096;

    /// <summary>
    /// The maximum length of a packet that can be sent.
    /// </summary>
    /// <remarks>
    /// Excludes compression; refers only to the raw length before sending.
    /// </remarks>
    public const int PACKET_DATA_MAX_SIZE = PACKET_MAX_SIZE - PACKET_SIGNATURE_SIZE;

    /// <summary>
    /// The maximum size of an uncompressed packet.
    /// </summary>
    /// <remarks>
    /// Excluding the length of the signature.
    /// </remarks>
    public const int PACKET_UNCOMPRESSED_SIZE_LIMIT = PACKET_MAX_SIZE * 16;

    private static Tanuki instance = null!;
    private static Action? onInitialized;

    internal GameObject gameObject = null!;
    internal ManualLogSource manualLogSource = null!;

    private bool debug = false;
    private Types.Tanuki.Registers registers = null!;
    private Types.Tanuki.Providers providers = null!;
    private Types.Tanuki.Managers managers = null!;
    private Types.Tanuki.Services services = null!;
    private Types.Tanuki.Routers routers = null!;

    public static Tanuki Instance => instance;

    public Types.Tanuki.Registers Registers => registers;
    public Types.Tanuki.Providers Providers => providers;
    public Types.Tanuki.Managers Managers => managers;
    public Types.Tanuki.Services Services => services;
    public Types.Tanuki.Routers Routers => routers;
    public bool Debug { get => debug; set => debug = value; }

    public static event Action OnInitialized
    {
        add { onInitialized += value; }
        remove { onInitialized -= value; }
    }

    private Tanuki() { }

    public static void Initialize(GameObject owner)
    {
        if (!owner)
            return;

        if (instance is not null)
            return;

        ManualLogSource manualLogSource = new(MODULE_NAME);
        BepInEx.Logging.Logger.Sources.Add(manualLogSource);

        Types.Tanuki.Registers registers = new()
        {
            packets = new(manualLogSource)
        };

        Providers.Steam steamProvider = new();

        Types.Tanuki.Providers providers = new()
        {
            steam = steamProvider,
            currentSteamLobby = new(steamProvider),
            packets = new()
        };

        Types.Tanuki.Services services = new()
        {
            packetProcessor = new(manualLogSource, providers.packets),
            rateLimiter = null
        };

        Types.Tanuki.Routers routers = new()
        {
            packets = new(manualLogSource, registers.packets, services.packetProcessor, providers.currentSteamLobby)
        };

        Components.SteamNetworkingMessagePoller steamNetworkMessagePoller = owner.AddComponent<Components.SteamNetworkingMessagePoller>();
        steamNetworkMessagePoller.MessageChannel = STEAM_NETWORKING_MESSAGE_CHANNEL;

        Types.Tanuki.Managers managers = new()
        {
            packets = new(manualLogSource, registers.packets),
            network = new(
                providers.currentSteamLobby,
                steamNetworkMessagePoller,
                services,
                routers.packets
            )
        };

        instance = new()
        {
            manualLogSource = manualLogSource,
            managers = managers,
            providers = providers,
            registers = registers,
            services = services,
            routers = routers
        };

        onInitialized?.Invoke();
        onInitialized = null;
    }
}
