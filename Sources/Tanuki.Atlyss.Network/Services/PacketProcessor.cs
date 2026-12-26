using BepInEx.Logging;
using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using Tanuki.Atlyss.API.Network.Compression;
using Tanuki.Atlyss.API.Network.Packets;
using Tanuki.Atlyss.Network.Types.Packets;

namespace Tanuki.Atlyss.Network.Services;

public sealed class PacketProcessor
{
    private static readonly ArrayPool<byte> arrayPool = ArrayPool<byte>.Shared;

    private readonly ManualLogSource manualLogSource;
    private readonly Providers.Packets packetProvider;

    internal PacketProcessor(ManualLogSource manualLogSource, Providers.Packets packetProvider)
    {
        this.manualLogSource = manualLogSource;
        this.packetProvider = packetProvider;
    }

    /// <remarks>
    /// <see cref="PackedPacket"/> must be disposed after use.
    /// </remarks>
    public bool TryPack<TPacket>(
        Descriptor descriptor,
        TPacket packet,
        [NotNullWhen(true)] out PackedPacket? packedPacket)
        where TPacket : Packet, new()
    {
        packedPacket = null;

        int maxDataSize = packet.GetMaxSize();

        if (maxDataSize > Tanuki.PACKET_UNCOMPRESSED_SIZE_LIMIT)
        {
            if (Tanuki.Instance.Debug)
                manualLogSource.LogError($"The maximum size of the packet {typeof(TPacket).FullName} is {maxDataSize}, which exceeds the limit.");

            return false;
        }

        byte[] dataBuffer = arrayPool.Rent(maxDataSize);
        byte[]? compressedBuffer = null;
        byte[]? packetBuffer = null;
        ICompressionProvider? compressionProvider = descriptor.CompressionProvider;

        try
        {
            int dataLength = packet.Serialize(dataBuffer.AsSpan(0, maxDataSize));

            if (dataLength > maxDataSize)
            {
                if (Tanuki.Instance.Debug)
                    manualLogSource.LogError($"The size of the serialized packet {typeof(TPacket).FullName} is {dataLength}, which exceeds the limit.");

                return false;
            }

            ReadOnlySpan<byte> data = dataBuffer.AsSpan(0, dataLength);

            if (compressionProvider is not null)
            {
                int maxCompressedSize = compressionProvider.GetCompressedSize(dataLength);

                compressedBuffer = arrayPool.Rent(maxCompressedSize);

                if (!compressionProvider.TryCompress(data, compressedBuffer.AsSpan(0, maxCompressedSize), out int compressedLength))
                {
                    if (Tanuki.Instance.Debug)
                        manualLogSource.LogError($"Failed to compress packet {typeof(TPacket).FullName}.");

                    return false;
                }

                data = compressedBuffer.AsSpan(0, compressedLength);
            }

            int totalLength = Tanuki.PACKET_SIGNATURE_SIZE + data.Length;

            if (totalLength > Tanuki.PACKET_MAX_SIZE)
            {
                if (Tanuki.Instance.Debug)
                    manualLogSource.LogError($"The final size of packet {typeof(TPacket).FullName} is {totalLength}, which exceeds the limit.");

                return false;
            }

            packetBuffer = arrayPool.Rent(totalLength);

            BinaryPrimitives.WriteUInt64LittleEndian(
                packetBuffer.AsSpan(0, Tanuki.PACKET_SIGNATURE_SIZE),
                descriptor.Signature
            );

            data.CopyTo(packetBuffer.AsSpan(Tanuki.PACKET_SIGNATURE_SIZE));

            packedPacket = new PackedPacket(packetBuffer, totalLength);
            packetBuffer = null;

            return true;
        }
        finally
        {
            arrayPool.Return(dataBuffer);

            if (compressedBuffer is not null)
                arrayPool.Return(compressedBuffer);

            if (packetBuffer is not null)
                arrayPool.Return(packetBuffer);
        }
    }

    /// <remarks>
    /// Data size and signature aren't checked during operation.
    /// </remarks>
    public bool TryUnpack<TPacket>(
        Descriptor descriptor,
        ReadOnlySpan<byte> packetData,
        [NotNullWhen(true)] out TPacket? packet)
        where TPacket : Packet, new()
    {
        packet = null;

        ReadOnlySpan<byte> payload = packetData[Tanuki.PACKET_SIGNATURE_SIZE..];
        byte[]? decompressedBuffer = null;
        ICompressionProvider? compressionProvider = descriptor.CompressionProvider;

        try
        {
            if (compressionProvider is not null)
            {
                if (!compressionProvider.TryGetDecompressedSize(payload, out int maxDecompressedSize))
                {
                    if (Tanuki.Instance.Debug)
                        manualLogSource.LogError($"The declared size of packet {typeof(TPacket).FullName} is invalid: {maxDecompressedSize}.");

                    return false;
                }

                decompressedBuffer = arrayPool.Rent(maxDecompressedSize);

                if (!compressionProvider.TryDecompress(payload, decompressedBuffer.AsSpan(0, maxDecompressedSize), out int decompressedLength))
                {
                    if (Tanuki.Instance.Debug)
                        manualLogSource.LogError($"Failed to decompress packet {typeof(TPacket).FullName}.");

                    return false;
                }

                payload = decompressedBuffer.AsSpan(0, decompressedLength);
            }

            TPacket unpacked = packetProvider.Create<TPacket>();
            unpacked.Deserialize(payload);

            packet = unpacked;
            return true;
        }
        finally
        {
            if (decompressedBuffer is not null)
                arrayPool.Return(decompressedBuffer);
        }
    }
}
