using Steamworks;
using System;
using System.Diagnostics.CodeAnalysis;
using Tanuki.Atlyss.Core.Bases;
using Tanuki.ExamplePlugin.Helpers;
using Tanuki.ExamplePlugin.Packets;

namespace Tanuki.ExamplePlugin;

// Translation files must be created manually, if used.
// Command files can be generated if they do not exist. Missing commands are automatically added.
// Inheriting from the base plugin is optional, but some features will not be available.

[BepInEx.BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
[BepInEx.BepInDependency(Atlyss.Core.PluginInfo.GUID, BepInEx.BepInDependency.DependencyFlags.HardDependency)]
public sealed class Main : Plugin
{
    private static Main instance = null!;

    public static Main Instance => instance; // Access to an instance from outside the main class.

    /// This is used to supress the unused method message.
    /// The Awake, Start, and some other methods are called by Unity regardless of their access modifiers.
    [SuppressMessage("CodeQuality", "IDE0051")]
    private void Awake()
    {
        instance = this; // Awake is executed once, and the plugin is assumed to be a singleton.

        // Hard dependency can be avoided.
        // It is not necessary to inherit from the base plugin if only specific functions are needed.
        // The framework's GUID is static: 9c00d52e10b8413f9ee4bfde81762442.

        if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("9c00d52e10b8413f9ee4bfde81762442"))
            Logger.LogInfo("Tanuki.Atlyss is found.");

        // Link to the initialization of specific modules.
        Atlyss.Core.Tanuki.OnInitialized += OnTanukiAtlyssCoreInitialized;
        Atlyss.Game.Tanuki.OnInitialized += OnTanukiAtlyssGameInitialized;
        Atlyss.Network.Tanuki.OnInitialized += OnTanukiAtlyssNetworkInitialized;
    }

    private void OnTanukiAtlyssCoreInitialized()
    {
        Logger.LogInfo("OnTanukiAtlyssCoreInitialized()");

        Atlyss.Core.Tanuki coreModule = Atlyss.Core.Tanuki.Instance;

        // In the base plugin, command registration is handled automatically.
        // In the case of soft dependency, the manual registration can be used.
        if (this is Plugin _)
            return;

        Type commandType = typeof(DirectMessage);

        // Registering a command.
        coreModule.Registers.Commands.RegisterCommand(commandType);

        // Denregistering a command.
        coreModule.Registers.Commands.DeregisterCommand(commandType);
    }

    private void OnTanukiAtlyssGameInitialized()
    {
        Logger.LogInfo("OnTanukiAtlyssGameInitialized()");

        Atlyss.Game.Tanuki gameModule = Atlyss.Game.Tanuki.Instance;
        Atlyss.Game.Providers.Player playerProvider = gameModule.Providers.Player;

        // When a player is added, not all data is synchronized immediately.
        playerProvider.OnPlayerAdded += OnPlayerAdded;

        // Loading ensures that the player's data have been synchronized at least once.
        playerProvider.OnPlayerLoaded += OnPlayerLoaded;

        // When a player is removed, the data may not be synchronized.
        playerProvider.OnPlayerRemoved += OnPlayerRemoved;
    }

    private void OnPlayerLoaded(Player player)
    {
        Logger.LogInfo($"OnPlayerLoaded(): {player.netId} {player._nickname}");
    }

    private void OnPlayerAdded(Player player)
    {
        Logger.LogInfo($"OnPlayerAdded(): {player.netId}");
    }

    private void OnPlayerRemoved(Player player)
    {
        Logger.LogInfo($"OnPlayerRemoved(): {player.netId}");
    }

    private void OnTanukiAtlyssNetworkInitialized()
    {
        Logger.LogInfo("OnTanukiAtlyssNetworkInitialized()");

        Atlyss.Network.Tanuki networkModule = Atlyss.Network.Tanuki.Instance;

        // Packet registration is required for identification and to receive data from clients.
        networkModule.Registers.Packets.Register<DirectMessage>();

        // Adding a packet handler.
        networkModule.Managers.Packets.AddHandler<DirectMessage>(HandleDirectMessagePacket);

        // Packets can be dropped if necessary.
        bool dropDirectMessages = false;
        networkModule.Managers.Packets.ChangeMuteState<DirectMessage>(dropDirectMessages);
    }

    // Direct message packet handler
    public void HandleDirectMessagePacket(CSteamID senderSteamId, DirectMessage packet)
    {
        Atlyss.Game.Providers.Player playerProvider = Atlyss.Game.Tanuki.Instance.Providers.Player;

        Player? senderPlayer = playerProvider.FindBySteamId(senderSteamId);

        if (senderPlayer is null)
            return;

        Chat.AddTranslatedMessage("DirectMessage.Sent", senderPlayer.netId, senderPlayer._nickname, packet.Text);
    }

    // Load runs automatically once the framework has initialized all the plugins.
    // At this stage, it's ensured that the core and other modules have been initialized.
    protected override void Load()
    {
        Logger.LogInfo("Load()");
    }

    protected override void Unload()
    {
        Logger.LogInfo("Unload()");
    }
}
