using Steamworks;
using System.Collections.Generic;
using System.Linq;
using Tanuki.Atlyss.API.Core.Commands;
using Tanuki.ExamplePlugin.Helpers;

namespace Tanuki.ExamplePlugin.Commands;

[CommandMetadata(EExecutionSide.Client, typeof(Atlyss.Core.Policies.Commands.Caller.Player))]
internal sealed class DirectMessage : ICommand
{
    private Atlyss.Game.Providers.Player PlayerProvider => Atlyss.Game.Tanuki.Instance.Providers.Player;
    private Atlyss.Network.Routers.Packets PacketsRouter => Atlyss.Network.Tanuki.Instance.Routers.Packets;

    public void Execute(IContext context)
    {
        IReadOnlyList<string> arguments = context.Arguments;

        Atlyss.Core.Types.Commands.Callers.Player caller = (Atlyss.Core.Types.Commands.Callers.Player)context.Caller;
        Player callerPlayer = caller.Instance;

        if (arguments.Count < 2)
        {
            Chat.AddTranslatedMessage("Commands.DirectMessage.InsufficientArguments");
            return;
        }

        Player? targetPlayer = PlayerProvider.FindByFlexibleInput(arguments[0]);

        if (targetPlayer is null)
        {
            Chat.AddTranslatedMessage("Commands.DirectMessage.PlayerNotFound");
            return;
        }

        if (targetPlayer == callerPlayer)
        {
            Chat.AddTranslatedMessage("Commands.DirectMessage.Self");
            return;
        }

        if (!ulong.TryParse(targetPlayer._steamID, out ulong steamId))
            return;

        string message = string.Join(' ', arguments.Skip(1));

        CSteamID targetSteamId = new(steamId);

        Packets.DirectMessage directMessagePacket = new()
        {
            Text = message
        };

        PacketsRouter.SendPacketToUser(targetSteamId, directMessagePacket, out EResult _);

        Chat.AddTranslatedMessage("DirectMessage.Sent", targetPlayer.netId, targetPlayer._nickname, message);
    }
}
