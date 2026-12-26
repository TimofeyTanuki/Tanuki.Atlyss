using System;
using System.Text;

namespace Tanuki.Atlyss.Shared.Serialization;

public sealed class BinaryString
{
    public static int ReadNullTerminated(ReadOnlySpan<byte> buffer, Encoding encoding, out string? value)
    {
        int length = buffer.IndexOf((byte)0);

        if (length < 0)
        {
            value = null;
            return 0;
        }

        value = encoding.GetString(buffer[..length]);

        return length + 1;
    }

    public static string? ReadNullTerminated(ReadOnlySpan<byte> buffer, Encoding encoding)
    {
        ReadNullTerminated(buffer, encoding, out string? value);
        return value;
    }

    public static int WriteNullTerminated(Span<byte> buffer, ReadOnlySpan<char> value, Encoding encoding)
    {
        int offset = encoding.GetBytes(value, buffer);
        buffer[offset] = 0;
        return offset + 1;
    }
}
