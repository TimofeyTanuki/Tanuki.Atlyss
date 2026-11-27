using Tanuki.Atlyss.API.Core.Commands;

namespace Tanuki.Atlyss.Core.Types.Commands.Callers;

public sealed class Player(global::Player instance) : ICaller
{
    public global::Player Instance { get; } = instance;
}
