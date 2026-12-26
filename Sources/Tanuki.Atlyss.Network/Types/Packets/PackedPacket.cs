using System;
using System.Buffers;

namespace Tanuki.Atlyss.Network.Types.Packets;

public sealed class PackedPacket : IDisposable
{
    private static readonly ArrayPool<byte> arrayPool = ArrayPool<byte>.Shared;

    private readonly byte[] buffer;
    private readonly int length;

    private bool disposed = false;

    public ArraySegment<byte> ArraySegment => new(buffer, 0, length);
    public ReadOnlySpan<byte> Array => buffer.AsSpan(0, length);
    public int Length => length;

    internal PackedPacket(byte[] buffer, int length)
    {
        this.buffer = buffer;
        this.length = length;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;

        arrayPool.Return(buffer);
    }
}
