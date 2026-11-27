namespace Tanuki.ExamplePlugin.Packets;

public class DirectMessage : Atlyss.Network.Bases.JsonObjectPacket<DirectMessage>
{
    public string Text { get; set; } = string.Empty;
}
