using System;

namespace Tanuki.Atlyss.API.Network.Compression;

public interface ICompressionProvider
{
    /// <returns>
    /// The maximum number of bytes required for compressed data.
    /// </returns>
    public int GetCompressedSize(int inputSize);

    /// <returns>
    /// Whether <paramref name="compressedData"/> declares a size that is valid and within the allowed limit.
    /// </returns>
    public bool TryGetDecompressedSize(ReadOnlySpan<byte> compressedData, out int size);

    /// <returns>
    /// Whether the input was compressed into <paramref name="output"/>.
    /// Size violations aren't failures; exceptions are reserved for invalid provider configuration.
    /// </returns>
    public bool TryCompress(ReadOnlySpan<byte> input, Span<byte> output, out int written);

    /// <returns>
    /// Whether the input was decompressed into <paramref name="output"/>.
    /// </returns>
    public bool TryDecompress(ReadOnlySpan<byte> input, Span<byte> output, out int written);
}
