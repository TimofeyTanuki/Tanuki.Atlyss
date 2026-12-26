using System.Text;

namespace Tanuki.Atlyss.Shared.Extensions;

public static class EncodingExtensions
{
    extension(Encoding encoding)
    {
        public int GetByteCountWithNullTerminator(string? value) => string.IsNullOrEmpty(value) ? 0 : encoding.GetByteCount(value) + 1;
    }
}
