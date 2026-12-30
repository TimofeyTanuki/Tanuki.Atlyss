# Tanuki.Atlyss

Tanuki.Atlyss is a plugin framework for [ATLYSS](https://store.steampowered.com/app/2768430/).<br>
It runs on [BepInEx](https://github.com/BepInEx/BepInEx), providing a wide variety of tools and simplifying development.<br>
The information provided below will be useful to both developers and regular users.

## Features

### Commands

Commands can be executed on either the client or the server. Their execution can be restricted using caller policies.<br>
Server-side commands are processed only by the host and can be executed by players who do not have the plugin installed.
```cs
[CommandMetadata(EExecutionSide.Client, typeof(Atlyss.Core.Policies.Commands.Caller.Player))]
internal sealed class BrandNewCommand : ICommand
{
    public void Execute(IContext context)
    {
        IReadOnlyList<string> arguments = context.Arguments;
        Atlyss.Core.Types.Commands.Callers.Player caller = (Atlyss.Core.Types.Commands.Callers.Player)context.Caller;
        Player player = caller.Instance;
    }
}
```
Command configurations can be customized on the client side.
Configuration files can be generated automatically, but it's recommended to use the ones provided with the plugins.<br>
Location: `BepInEx/config/{plugin}/{locale}.commands.json`
```json
{
  "AssemblyName.Commands.BrandNewCommand": {
    "Names": [
      "brandnewcommand",
      "bnc"
    ],
    "Help": "Example command",
    "Syntax": "<example> [helpful] <[syntax]>"
  }
}
```
If command names overlap across different plugins, only the first occurrence is registered. Therefore, it's recommended to use unique names and add alternative names so that the command remains available without changing the plugin's configuration.

Commands can be executed from the in-game chat.<br>
Arguments are separated by spaces, but mixed quoting can be used. Quote marks can be escaped using a backslash.<br>
> Input `/example 123 "argument with spaces" 456 'argument with \'other\' quotes'`<br>
> Result `["123", "argument with spaces", "456", "argument with 'other' quotes"]`

The command prefix is global. By default, it's `/`, but it can be changed in the [core configuration](#configuration).
```ini
[Commands]
Prefix = /
```

#### Built-in commands

| Command | Help |
|-|-|
| `/thelp [plugin names separated by spaces]` | Display a list of plugin commands. |
| `/treload [plugin names separated by spaces]` | Reload the specified plugins. |

### Translations

Translation files are stored alongside the plugin configuration files.<br>
Location: `BepInEx/config/{plugin}/{locale}.translations.json`
```json
{
  "TranslationKey": "Translated string, {0} {1} {2}",
  "AnotherTranslationKey": "example"
}
```
The plugin base first tries to use one of the preferred languages specified in the [core configuration](#configuration). If none of them is available, it falls back to the first available language.
Language names should be written in lowercase. It's recommended to always include a `neutral` option.
```ini
[Translations]
PreferredLanguages = neutral, english, russian
```
Translations can be accessed by inheriting from the base plugin class.
```cs
public sealed class BrandNewPlugin : Tanuki.Atlyss.Core.Bases.Plugin
{
    protected override void Load()
    {
        Logger.LogInfo(Translate("TranslationKey", "text", 12345, true)); // Output: "Translated string, text 12345 true"
    }
}
```

### Networking

Networking is built on Steam Networking and provides a simple way to send data either to everyone in the lobby or to individual clients.
```cs
// JsonObjectPacket<T> provides simple serialization using the JSON format.
public sealed class ExamplePacket : Tanuki.Atlyss.Network.Bases.JsonObjectPacket<ExamplePacket>
{
    public string Text { get; set; } = string.Empty;
    public float Number { get; set; } = 0;
}

private Atlyss.Network.Tanuki NetworkModule => Atlyss.Network.Tanuki.Instance;

private void OnTanukiAtlyssNetworkInitialized()
{
    // Packet registration is required for identification and to receive data from clients.
    NetworkModule.Registers.Packets.Register<ExamplePacket>();

    // Adding a packet handler.
    NetworkModule.Managers.Packets.AddHandler<ExamplePacket>(HandleExamplePacket);

    // Packets can be dropped if necessary.
    bool dropPackets = false;
    NetworkModule.Managers.Packets.ChangeMuteState<ExamplePacket>(dropPackets);
}

private void SendExamplePackets()
{
    ExamplePacket examplePacketInstance = new();

    NetworkModule.Routers.Packets.SendPacketToLobbyChat(examplePacketInstance);

    CSteamID target = CSteamID.Nil;
    NetworkModule.Routers.Packets.SendPacketToUser(target, examplePacketInstance, out EResult steamResult);
}

// Packet handler
public void HandleExamplePacket(CSteamID senderSteamId, ExamplePacket packet) { }
```

### Other

- [Tanuki.Atlyss.API](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Sources/Tanuki.Atlyss.API) - public API and contracts.

- [Tanuki.Atlyss.Core](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Sources/Tanuki.Atlyss.Core) - the main framework implementation.

- [Tanuki.Atlyss.Game](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Sources/Tanuki.Atlyss.Game) - game-specific patches, accessors, providers and extensions.

- [Tanuki.Atlyss.Network](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Sources/Tanuki.Atlyss.Network) - network communication and packet processing.

- [Tanuki.Atlyss.Shared](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Sources/Tanuki.Atlyss.Shared) - shared utilities, extensions.

Examples of usage can be found [here](https://github.com/TimofeyTanuki/Tanuki.Atlyss/tree/main/Examples/).

## Configuration

- Core configuration:<br>
  Location: `BepInEx/config/9c00d52e10b8413f9ee4bfde81762442.cfg`

## Installation

### Automatic

- [Thunderstore package](https://thunderstore.io/c/atlyss/p/Tanuki/Tanuki_Atlyss/)

### Manual

1. Install [BepInEx](https://docs.bepinex.dev/articles/user_guide/installation/index.html).

   *The [preconfigured package](https://thunderstore.io/c/atlyss/p/BepInEx/BepInExPack/) is recommended.*

2. Install [Tanuki.Atlyss](https://github.com/TimofeyTanuki/Tanuki.Atlyss/releases).

## Anything else?

- [Developer's personal website](https://tanu.su/)