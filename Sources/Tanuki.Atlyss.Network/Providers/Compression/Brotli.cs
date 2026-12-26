using System;
using System.Buffers.Binary;
using System.IO.Compression;
using Tanuki.Atlyss.API.Network.Compression;

namespace Tanuki.Atlyss.Network.Providers.Compression;

[Obsolete("Do not use until the Brotli library provided by Mono has been updated. CVE-2026-111497")]
public sealed class Brotli(int quality = 4, int maxDecompressedDataSize = Tanuki.PACKET_UNCOMPRESSED_SIZE_LIMIT) : ICompressionProvider
{
    private const int
        HEADER_SIZE = sizeof(int),
        MIN_QUALITY = 0,
        MAX_QUALITY = 11,
        WINDOW_BITS = 22;

    private readonly int quality =
        quality >= MIN_QUALITY && quality <= MAX_QUALITY ?
            quality
            :
            throw new ArgumentOutOfRangeException(nameof(quality), quality, $"The quality must be between {MIN_QUALITY} and {MAX_QUALITY}.");

    private readonly int maxDecompressedDataSize = maxDecompressedDataSize;

    public int GetCompressedSize(int inputSize) =>
        HEADER_SIZE + BrotliEncoder.GetMaxCompressedLength(inputSize);

    public bool TryGetDecompressedSize(ReadOnlySpan<byte> compressedData, out int size)
    {
        size = 0;

        if (compressedData.Length < HEADER_SIZE)
            return false;

        size = (int)BinaryPrimitives.ReadUInt32LittleEndian(compressedData);

        return size >= 0 && size <= maxDecompressedDataSize;
    }

    public bool TryCompress(ReadOnlySpan<byte> input, Span<byte> output, out int written)
    {
        written = 0;

        if (output.Length < HEADER_SIZE || !BrotliEncoder.TryCompress(input, output[HEADER_SIZE..], out int compressedLength, quality, WINDOW_BITS))
            return false;

        BinaryPrimitives.WriteUInt32LittleEndian(output[..HEADER_SIZE], (uint)input.Length);

        written = HEADER_SIZE + compressedLength;
        return true;
    }

    public bool TryDecompress(ReadOnlySpan<byte> input, Span<byte> output, out int written)
    {
        written = 0;

        if (!TryGetDecompressedSize(input, out int originalSize) || output.Length < originalSize)
            return false;

        if (!BrotliDecoder.TryDecompress(input[HEADER_SIZE..], output[..originalSize], out int decompressedLength) ||
            decompressedLength != originalSize)
            return false;

        written = decompressedLength;
        return true;
    }
}
